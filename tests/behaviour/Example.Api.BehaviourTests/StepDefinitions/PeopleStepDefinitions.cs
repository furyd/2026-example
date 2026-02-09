using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Example.Api.BehaviourTests.Support;
using Example.Api.BehaviourTests.Support.Repositories;
using Example.Api.BehaviourTests.Support.Services;
using Example.Api.Features.People.Models.Requests;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Services.Interfaces;
using FluentAssertions;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using OneOf;
using OneOf.Types;

namespace Example.Api.BehaviourTests.StepDefinitions;

/// <summary>
/// Step definitions for People API integration tests using Reqnroll and WebApplicationFactory.
/// </summary>
[Binding]
public sealed class PeopleStepDefinitions : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ScenarioContext _scenarioContext;
    private ApiWebApplicationFactory? _factory;
    private HttpClient? _client;
    private HttpResponseMessage? _lastResponse;
    private List<PersonResponse>? _lastPeople;
    private string? _lastScrollToken;
    private PersonResponse? _firstPerson;
    private PersonResponse? _secondPerson;
    private Guid? _createdPersonId;
    private Guid[] _lastIds;

    /// <summary>
    /// Initializes the test host and HTTP client for scenario execution.
    /// </summary>
    public PeopleStepDefinitions(ScenarioContext scenarioContext)
    {
        _scenarioContext = scenarioContext;
        _lastIds = [];
    }

    /// <summary>
    /// Initializes the test host and HTTP client for the scenario.
    /// </summary>
    [BeforeScenario]
    public void InitializeScenario()
    {
        _factory = new ApiWebApplicationFactory(ConfigureScenarioServices);
        _client = _factory.CreateClient();
    }

    /// <summary>
    /// Disposes of the test host and HTTP client resources.
    /// </summary>
    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }

    /// <summary>
    /// Requests the first scroll page with the specified page size.
    /// </summary>
    /// <param name="pageSize">The page size to request.</param>
    [When("I request the first scroll page with page size {int}")]
    public async Task WhenIRequestTheFirstScrollPageWithPageSize(int pageSize)
    {
        _lastResponse = await GetClient().GetAsync($"/people?page-size={pageSize}");

        if (_lastResponse.StatusCode == HttpStatusCode.OK)
        {
            _lastScrollToken = _lastResponse.Headers.GetValues("x-scroll-token").Single();
            _lastPeople = await ReadPeopleAsync(_lastResponse);
            _lastIds = _lastPeople.Select(item => item.Id).ToArray();
        }
        else
        {
            _lastPeople = [];
        }
    }

    /// <summary>
    /// Requests the next scroll page using the previously received token.
    /// </summary>
    [When("I request the next scroll page using the token")]
    public async Task WhenIRequestTheNextScrollPageUsingTheToken()
    {
        _lastScrollToken.Should().NotBeNull();

        var httpClient = GetClient();
        httpClient.DefaultRequestHeaders.Remove("x-scroll-token");
        httpClient.DefaultRequestHeaders.Add("x-scroll-token", _lastScrollToken!);

        _lastResponse = await httpClient.GetAsync("/people?page-size=5");
        _lastPeople = _lastResponse.StatusCode == HttpStatusCode.OK
            ? await ReadPeopleAsync(_lastResponse)
            : [];
    }

    /// <summary>
    /// Requests a scroll page with an invalid continuation token.
    /// </summary>
    [When("I request the scroll page with an invalid token")]
    public async Task WhenIRequestTheScrollPageWithAnInvalidToken()
    {
        var httpClient = GetClient();
        httpClient.DefaultRequestHeaders.Remove("x-scroll-token");
        httpClient.DefaultRequestHeaders.Add("x-scroll-token", "invalid-token");

        _lastResponse = await httpClient.GetAsync("/people?page-size=5");
    }

    /// <summary>
    /// Requests a full scroll page sized to return the entire dataset.
    /// </summary>
    /// <param name="pageSize">The page size to request.</param>
    [When("I request the full scroll page with page size {int}")]
    public async Task WhenIRequestTheFullScrollPageWithPageSize(int pageSize)
    {
        _lastResponse = await GetClient().GetAsync($"/people?page-size={pageSize}");

        if (_lastResponse.StatusCode == HttpStatusCode.OK)
        {
            _lastScrollToken = _lastResponse.Headers.GetValues("x-scroll-token").Single();
            _lastPeople = await ReadPeopleAsync(_lastResponse);
            _lastIds = _lastPeople.Select(item => item.Id).ToArray();
        }
        else
        {
            _lastPeople = [];
        }
    }

    /// <summary>
    /// Requests a paged list of people.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    /// <param name="pageSize">The page size to request.</param>
    [When("I request page {int} with page size {int}")]
    public async Task WhenIRequestPageWithPageSize(int pageNumber, int pageSize)
    {
        _lastResponse = await GetClient().GetAsync($"/people/page/{pageNumber}?page-number={pageNumber}&page-size={pageSize}");
        _lastPeople = _lastResponse.StatusCode == HttpStatusCode.OK
            ? await ReadPeopleAsync(_lastResponse)
            : [];
    }

    /// <summary>
    /// Requests a paged list without query parameters.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    [When("I request page {int} without query parameters")]
    public async Task WhenIRequestPageWithoutQueryParameters(int pageNumber)
    {
        _lastResponse = await GetClient().GetAsync($"/people/page/{pageNumber}");
        _lastPeople = _lastResponse.StatusCode == HttpStatusCode.OK
            ? await ReadPeopleAsync(_lastResponse)
            : [];
    }

    /// <summary>
    /// Requests a paged list with unrelated query parameters only.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    [When("I request page {int} with unrelated query parameters")]
    public async Task WhenIRequestPageWithUnrelatedQueryParameters(int pageNumber)
    {
        _lastResponse = await GetClient().GetAsync($"/people/page/{pageNumber}?foo=bar");
        _lastPeople = _lastResponse.StatusCode == HttpStatusCode.OK
            ? await ReadPeopleAsync(_lastResponse)
            : [];
    }

    /// <summary>
    /// Requests a paged list with an invalid page size.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    [When("I request page {int} with invalid page size")]
    public async Task WhenIRequestPageWithInvalidPageSize(int pageNumber)
    {
        _lastResponse = await GetClient().GetAsync($"/people/page/{pageNumber}?page-number={pageNumber}&page-size=invalid");
        _lastPeople = _lastResponse.StatusCode == HttpStatusCode.OK
            ? await ReadPeopleAsync(_lastResponse)
            : [];
    }

    /// <summary>
    /// Retrieves an existing person to use in subsequent steps.
    /// </summary>
    [Given("an existing person is available")]
    public async Task GivenAnExistingPersonIsAvailable()
    {
        _firstPerson = await GetFirstPersonAsync();
    }

    /// <summary>
    /// Requests a person by their unique identifier.
    /// </summary>
    [When("I request the person by id")]
    public async Task WhenIRequestThePersonById()
    {
        _firstPerson.Should().NotBeNull();
        _lastResponse = await GetClient().GetAsync($"/people/{_firstPerson!.Id}");
    }

    /// <summary>
    /// Requests a missing person by id.
    /// </summary>
    [When("I request a missing person by id")]
    public async Task WhenIRequestAMissingPersonById()
    {
        _lastResponse = await GetClient().GetAsync($"/people/{Guid.NewGuid()}");
    }

    /// <summary>
    /// Requests a person by an invalid identifier.
    /// </summary>
    [When("I request a person with an invalid id")]
    public async Task WhenIRequestAPersonWithAnInvalidId()
    {
        _lastResponse = await GetClient().GetAsync("/people/not-a-guid");
    }

    /// <summary>
    /// Requests a person by their government identifier.
    /// </summary>
    [When("I request the person by government id")]
    public async Task WhenIRequestThePersonByGovernmentId()
    {
        _firstPerson.Should().NotBeNull();
        _lastResponse = await GetClient().GetAsync($"/people/government/{_firstPerson!.GovernmentId}");
    }

    /// <summary>
    /// Requests a missing person by government identifier.
    /// </summary>
    [When("I request a missing person by government id")]
    public async Task WhenIRequestAMissingPersonByGovernmentId()
    {
        _lastResponse = await GetClient().GetAsync($"/people/government/{Guid.NewGuid()}");
    }

    /// <summary>
    /// Creates a person with a unique government identifier.
    /// </summary>
    /// <param name="givenName">The given name to use.</param>
    /// <param name="familyName">The family name to use.</param>
    [When("I create a person named {string} {string} with a unique government id")]
    public async Task WhenICreateAPersonNamedWithAUniqueGovernmentId(string givenName, string familyName)
    {
        var request = new PersonRequest
        {
            GivenName = givenName,
            FamilyName = familyName,
            GovernmentId = Guid.NewGuid().ToString()
        };

        _lastResponse = await GetClient().PostAsJsonAsync("/people", request);
    }

    /// <summary>
    /// Creates a person with missing fields.
    /// </summary>
    [When("I create a person with missing fields")]
    public async Task WhenICreateAPersonWithMissingFields()
    {
        var request = new PersonRequest();
        _lastResponse = await GetClient().PostAsJsonAsync("/people", request);
    }

    /// <summary>
    /// Creates a person using a duplicate government identifier.
    /// </summary>
    [When("I create a person with a duplicate government id")]
    public async Task WhenICreateAPersonWithADuplicateGovernmentId()
    {
        _firstPerson.Should().NotBeNull();

        var request = new PersonRequest
        {
            GivenName = _firstPerson!.GivenName,
            FamilyName = _firstPerson.FamilyName,
            GovernmentId = _firstPerson.GovernmentId
        };

        _lastResponse = await GetClient().PostAsJsonAsync("/people", request);
    }

    /// <summary>
    /// Creates a person for update tests.
    /// </summary>
    [Given("a person exists for update")]
    public async Task GivenAPersonExistsForUpdate()
    {
        _createdPersonId = await CreatePersonAsync("Grace", "Hopper");
    }

    /// <summary>
    /// Updates the previously created person.
    /// </summary>
    [When("I update the person with new details")]
    public async Task WhenIUpdateThePersonWithNewDetails()
    {
        _createdPersonId.Should().NotBeNull();

        var request = new PersonRequest
        {
            GivenName = "Updated",
            FamilyName = "Person",
            GovernmentId = Guid.NewGuid().ToString()
        };

        _lastResponse = await GetClient().PutAsJsonAsync($"/people/{_createdPersonId}", request);
    }

    /// <summary>
    /// Attempts to update a missing person.
    /// </summary>
    [When("I update a missing person")]
    public async Task WhenIUpdateAMissingPerson()
    {
        var request = new PersonRequest
        {
            GivenName = "Missing",
            FamilyName = "Person",
            GovernmentId = Guid.NewGuid().ToString()
        };

        _lastResponse = await GetClient().PutAsJsonAsync($"/people/{Guid.NewGuid()}", request);
    }

    /// <summary>
    /// Attempts to update a person using an invalid identifier.
    /// </summary>
    [When("I update the person with an invalid id")]
    public async Task WhenIUpdateThePersonWithAnInvalidId()
    {
        var request = new PersonRequest
        {
            GivenName = "Invalid",
            FamilyName = "Identifier",
            GovernmentId = Guid.NewGuid().ToString()
        };

        _lastResponse = await GetClient().PutAsJsonAsync("/people/not-a-guid", request);
    }

    /// <summary>
    /// Attempts to update a person with missing fields.
    /// </summary>
    [When("I update the person with missing fields")]
    public async Task WhenIUpdateThePersonWithMissingFields()
    {
        _createdPersonId ??= await CreatePersonAsync("Grace", "Hopper");

        var request = new PersonRequest();

        _lastResponse = await GetClient().PutAsJsonAsync($"/people/{_createdPersonId}", request);
    }

    /// <summary>
    /// Creates two people to use in duplicate government id checks.
    /// </summary>
    [Given("two people exist")]
    public async Task GivenTwoPeopleExist()
    {
        _firstPerson = await CreatePersonAndGetAsync("Ada", "Lovelace");
        _secondPerson = await CreatePersonAndGetAsync("Alan", "Turing");
    }

    /// <summary>
    /// Updates the second person to use the first person's government id.
    /// </summary>
    [When("I update the second person using the first person's government id")]
    public async Task WhenIUpdateTheSecondPersonUsingTheFirstPersonsGovernmentId()
    {
        _firstPerson.Should().NotBeNull();
        _secondPerson.Should().NotBeNull();

        var request = new PersonRequest();

        _lastResponse = await GetClient().PutAsJsonAsync($"/people/{_secondPerson.Id}", request);
    }

    /// <summary>
    /// Creates a person for deletion tests.
    /// </summary>
    [Given("a person exists for deletion")]
    public async Task GivenAPersonExistsForDeletion()
    {
        _createdPersonId = await CreatePersonAsync("Alan", "Turing");
    }

    /// <summary>
    /// Deletes the previously created person.
    /// </summary>
    [When("I delete the person")]
    public async Task WhenIDeleteThePerson()
    {
        _createdPersonId.Should().NotBeNull();
        _lastResponse = await GetClient().DeleteAsync($"/people/{_createdPersonId}");
    }

    /// <summary>
    /// Attempts to delete a missing person.
    /// </summary>
    [When("I delete a missing person")]
    public async Task WhenIDeleteAMissingPerson()
    {
        _lastResponse = await GetClient().DeleteAsync($"/people/{Guid.NewGuid()}");
    }

    /// <summary>
    /// Attempts to delete a person using an invalid identifier.
    /// </summary>
    [When("I delete a person with an invalid id")]
    public async Task WhenIDeleteAPersonWithAnInvalidId()
    {
        _lastResponse = await GetClient().DeleteAsync("/people/not-a-guid");
    }

    /// <summary>
    /// Asserts the status code of the last response.
    /// </summary>
    /// <param name="statusCode">The expected status code.</param>
    [Then("the response status code should be {int}")]
    public void ThenTheResponseStatusCodeShouldBe(int statusCode)
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.StatusCode.Should().Be((HttpStatusCode)statusCode);
    }

    /// <summary>
    /// Asserts the response contains a scroll token header.
    /// </summary>
    [Then("the response should include a scroll token header")]
    public void ThenTheResponseShouldIncludeAScrollTokenHeader()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Contains("x-scroll-token").Should().BeTrue();
    }

    /// <summary>
    /// Asserts the response includes validation errors for the specified field.
    /// </summary>
    /// <param name="fieldName">The expected field name.</param>
    [Then("the response should include validation errors for {string}")]
    public async Task ThenTheResponseShouldIncludeValidationErrorsFor(string fieldName)
    {
        _lastResponse.Should().NotBeNull();
        var content = await _lastResponse!.Content.ReadAsStringAsync();

        content.Should().NotBeNullOrWhiteSpace();

        using var document = JsonDocument.Parse(content);
        var errors = FindPropertyIgnoreCase(document.RootElement, "errors");

        errors.HasValue.Should().BeTrue();

        var fieldErrors = FindPropertyIgnoreCase(errors!.Value, fieldName);

        fieldErrors.HasValue.Should().BeTrue();
        fieldErrors!.Value.ValueKind.Should().Be(JsonValueKind.Array);
        fieldErrors.Value.GetArrayLength().Should().BeGreaterThan(0);
    }

    /// <summary>
    /// Asserts the response does not contain a scroll token header.
    /// </summary>
    [Then("the response should not include a scroll token header")]
    public void ThenTheResponseShouldNotIncludeAScrollTokenHeader()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Contains("x-scroll-token").Should().BeFalse();
    }

    /// <summary>
    /// Asserts the response contains paging link headers.
    /// </summary>
    [Then("the response should include paging link headers")]
    public void ThenTheResponseShouldIncludePagingLinkHeaders()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Contains("Link").Should().BeTrue();
    }

    /// <summary>
    /// Asserts the response does not contain paging link headers.
    /// </summary>
    [Then("the response should not include paging link headers")]
    public void ThenTheResponseShouldNotIncludePagingLinkHeaders()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Contains("Link").Should().BeFalse();
    }

    /// <summary>
    /// Asserts the paging link header includes the specified page size.
    /// </summary>
    /// <param name="pageSize">The expected page size.</param>
    [Then("the paging links should include page size {int}")]
    public void ThenThePagingLinksShouldIncludePageSize(int pageSize)
    {
        var linkHeader = GetLinkHeaderValue();
        linkHeader.Should().Contain($"page-size={pageSize}");
    }

    /// <summary>
    /// Asserts the paging link header does not include any page size.
    /// </summary>
    [Then("the paging links should not include page size")]
    public void ThenThePagingLinksShouldNotIncludePageSize()
    {
        var linkHeader = GetLinkHeaderValue();
        linkHeader.Should().NotContain("page-size=");
    }

    /// <summary>
    /// Asserts the paging links include a previous relation.
    /// </summary>
    [Then("the paging links should include a previous link")]
    public void ThenThePagingLinksShouldIncludePreviousLink()
    {
        var linkHeader = GetLinkHeaderValue();
        linkHeader.Should().Contain("rel=\"prev\"");
    }

    /// <summary>
    /// Asserts the paging links include a next relation.
    /// </summary>
    [Then("the paging links should include a next link")]
    public void ThenThePagingLinksShouldIncludeNextLink()
    {
        var linkHeader = GetLinkHeaderValue();
        linkHeader.Should().Contain("rel=\"next\"");
    }

    /// <summary>
    /// Asserts the response includes people results.
    /// </summary>
    [Then("the response should include people results")]
    public void ThenTheResponseShouldIncludePeopleResults()
    {
        _lastPeople.Should().NotBeNull();
        _lastPeople.Should().NotBeEmpty();
    }

    /// <summary>
    /// Asserts the response does not include people results.
    /// </summary>
    [Then("the response should not include people results")]
    public void ThenTheResponseShouldNotIncludePeopleResults()
    {
        _lastPeople.Should().NotBeNull();
        _lastPeople.Should().BeEmpty();
    }

    /// <summary>
    /// Asserts the next scroll page starts after the previous page.
    /// </summary>
    [Then("the next page should start after the previous page")]
    public void ThenTheNextPageShouldStartAfterThePreviousPage()
    {
        _lastIds.Should().NotBeEmpty();
        _lastPeople.Should().NotBeNull();

        if (_lastPeople!.Count > 0)
        {
            _lastPeople.Select(item => item.Id).Intersect(_lastIds).Should().BeEmpty();
        }
    }

    /// <summary>
    /// Asserts the response contains a location header.
    /// </summary>
    [Then("the response should include a location header")]
    public void ThenTheResponseShouldIncludeALocationHeader()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Location.Should().NotBeNull();
    }

    /// <summary>
    /// Asserts the deleted person cannot be retrieved.
    /// </summary>
    [Then("the deleted person cannot be retrieved")]
    public async Task ThenTheDeletedPersonCannotBeRetrieved()
    {
        _createdPersonId.Should().NotBeNull();

        var response = await GetClient().GetAsync($"/people/{_createdPersonId}");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    /// <summary>
    /// Reads a list of people from an HTTP response.
    /// </summary>
    /// <param name="response">The response containing JSON content.</param>
    private static async Task<List<PersonResponse>> ReadPeopleAsync(HttpResponseMessage response)
    {
        var people = await response.Content.ReadFromJsonAsync<List<PersonResponse>>(JsonOptions);

        return people ?? [];
    }

    /// <summary>
    /// Retrieves the paging Link header value.
    /// </summary>
    private string GetLinkHeaderValue()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Contains("Link").Should().BeTrue();

        return string.Join(",", _lastResponse.Headers.GetValues("Link"));
    }

    private static JsonElement? FindPropertyIgnoreCase(JsonElement element, string propertyName)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                return property.Value;
            }
        }

        return null;
    }

    /// <summary>
    /// Retrieves the first person from the scroll endpoint.
    /// </summary>
    private async Task<PersonResponse> GetFirstPersonAsync()
    {
        var response = await GetClient().GetAsync("/people?page-size=2");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var people = await ReadPeopleAsync(response);

        people.Should().NotBeEmpty();

        return people[0];
    }

    /// <summary>
    /// Creates a person and returns the resulting identifier.
    /// </summary>
    /// <param name="givenName">The given name value.</param>
    /// <param name="familyName">The family name value.</param>
    private async Task<Guid> CreatePersonAsync(string givenName, string familyName)
    {
        var request = new PersonRequest
        {
            GivenName = givenName,
            FamilyName = familyName,
            GovernmentId = $"{givenName}-{familyName}-{Guid.NewGuid():N}"
        };

        var response = await GetClient().PostAsJsonAsync("/people", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var location = response.Headers.Location!;
        var getResponse = await GetClient().GetAsync(location);

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var person = await getResponse.Content.ReadFromJsonAsync<PersonResponse>(JsonOptions);

        person.Should().NotBeNull();

        return person.Id;
    }

    /// <summary>
    /// Creates a person and returns the full response object.
    /// </summary>
    /// <param name="givenName">The given name value.</param>
    /// <param name="familyName">The family name value.</param>
    private async Task<PersonResponse> CreatePersonAndGetAsync(string givenName, string familyName)
    {
        var createdId = await CreatePersonAsync(givenName, familyName);

        var response = await GetClient().GetAsync($"/people/{createdId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var person = await response.Content.ReadFromJsonAsync<PersonResponse>(JsonOptions);

        person.Should().NotBeNull();

        return person;
    }

    /// <summary>
    /// Represents the response shape for a person.
    /// </summary>
    private sealed class PersonResponse
    {
        public Guid Id { get; init; }

        public string GivenName { get; init; } = string.Empty;

        public string FamilyName { get; init; } = string.Empty;

        public string GovernmentId { get; init; } = string.Empty;
    }

    private HttpClient GetClient()
    {
        return _client ?? throw new InvalidOperationException("HTTP client was not initialized.");
    }

    private void ConfigureScenarioServices(IServiceCollection services)
    {
        if (_scenarioContext.ScenarioInfo.Tags.Contains("scroll-empty"))
        {
            services.RemoveAll<IPeopleReadRepository>();
            services.AddSingleton<IPeopleReadRepository, EmptyPeopleReadRepository>();
        }

        if (_scenarioContext.ScenarioInfo.Tags.Contains("page-empty"))
        {
            services.RemoveAll<IPeopleReadRepository>();
            services.AddSingleton<IPeopleReadRepository, EmptyPeopleReadRepository>();
        }

        if (_scenarioContext.ScenarioInfo.Tags.Contains("create-domain-validation"))
        {
            services.RemoveAll<IPeopleService>();
            services.AddSingleton<IPeopleService>(new ConfigurablePeopleService(
                (_, _) => Task.FromResult<OneOf<Guid?, Exception>>(new ValidationException("domain")),
                (_, _, _) => Task.FromResult<OneOf<None, Exception>>(new None())));
        }

        if (_scenarioContext.ScenarioInfo.Tags.Contains("create-exception"))
        {
            services.RemoveAll<IPeopleService>();
            services.AddSingleton<IPeopleService>(new ConfigurablePeopleService(
                (_, _) => Task.FromResult<OneOf<Guid?, Exception>>(new Exception("create failed")),
                (_, _, _) => Task.FromResult<OneOf<None, Exception>>(new None())));
        }

        if (_scenarioContext.ScenarioInfo.Tags.Contains("update-domain-validation"))
        {
            services.RemoveAll<IPeopleService>();
            services.AddSingleton<IPeopleService, UpdateDomainValidationPeopleService>();
        }

        if (_scenarioContext.ScenarioInfo.Tags.Contains("update-exception"))
        {
            services.RemoveAll<IPeopleService>();
            services.AddSingleton<IPeopleService, UpdateExceptionPeopleService>();
        }

    }
}
