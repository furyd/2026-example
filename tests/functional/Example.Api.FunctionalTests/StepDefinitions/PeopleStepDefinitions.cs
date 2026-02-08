using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Example.Api.Features.People.Models.Requests;
using FluentAssertions;

namespace Example.Api.FunctionalTests.StepDefinitions;

/// <summary>
/// Step definitions for People API functional tests against a live endpoint.
/// </summary>
[Binding]
public sealed class PeopleStepDefinitions : IDisposable
{
    private const string BaseUrlEnvironmentVariable = "FUNCTIONAL_TEST_BASE_URL";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _client;
    private HttpResponseMessage? _lastResponse;
    private List<PersonResponse>? _lastPeople;
    private string? _lastScrollToken;
    private int? _lastRowId;
    private PersonResponse? _firstPerson;
    private PersonResponse? _secondPerson;
    private Guid? _createdPersonId;

    /// <summary>
    /// Initializes the test host and HTTP client for scenario execution.
    /// </summary>
    public PeopleStepDefinitions()
    {
        var baseUrl = Environment.GetEnvironmentVariable(BaseUrlEnvironmentVariable);

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException($"Missing environment variable: {BaseUrlEnvironmentVariable}");
        }

        _client = new HttpClient
        {
            BaseAddress = new Uri(baseUrl, UriKind.Absolute)
        };
    }

    /// <summary>
    /// Disposes of the test host and HTTP client resources.
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
    }

    /// <summary>
    /// Requests the first scroll page with the specified page size.
    /// </summary>
    /// <param name="pageSize">The page size to request.</param>
    [When("I request the first scroll page with page size {int}")]
    public async Task WhenIRequestTheFirstScrollPageWithPageSize(int pageSize)
    {
        _lastResponse = await _client.GetAsync($"/people?page-size={pageSize}");
        _lastResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        _lastScrollToken = _lastResponse.Headers.GetValues("x-scroll-token").Single();
        _lastPeople = await ReadPeopleAsync(_lastResponse);
        _lastRowId = _lastPeople[^1].RowId;
    }

    /// <summary>
    /// Requests the next scroll page using the previously received token.
    /// </summary>
    [When("I request the next scroll page using the token")]
    public async Task WhenIRequestTheNextScrollPageUsingTheToken()
    {
        _lastScrollToken.Should().NotBeNull();

        _client.DefaultRequestHeaders.Remove("x-scroll-token");
        _client.DefaultRequestHeaders.Add("x-scroll-token", _lastScrollToken!);

        _lastResponse = await _client.GetAsync("/people?page-size=5");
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
        _client.DefaultRequestHeaders.Remove("x-scroll-token");
        _client.DefaultRequestHeaders.Add("x-scroll-token", "invalid-token");

        _lastResponse = await _client.GetAsync("/people?page-size=5");
    }

    /// <summary>
    /// Requests a full scroll page sized to return the entire dataset.
    /// </summary>
    /// <param name="pageSize">The page size to request.</param>
    [When("I request the full scroll page with page size {int}")]
    public async Task WhenIRequestTheFullScrollPageWithPageSize(int pageSize)
    {
        _lastResponse = await _client.GetAsync($"/people?page-size={pageSize}");
        _lastResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        _lastScrollToken = _lastResponse.Headers.GetValues("x-scroll-token").Single();
        _lastPeople = await ReadPeopleAsync(_lastResponse);
        _lastRowId = _lastPeople[^1].RowId;
    }

    /// <summary>
    /// Requests a paged list of people.
    /// </summary>
    /// <param name="pageNumber">The page number to request.</param>
    /// <param name="pageSize">The page size to request.</param>
    [When("I request page {int} with page size {int}")]
    public async Task WhenIRequestPageWithPageSize(int pageNumber, int pageSize)
    {
        _lastResponse = await _client.GetAsync($"/people/page/{pageNumber}?page-number={pageNumber}&page-size={pageSize}");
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
        _lastResponse = await _client.GetAsync($"/people/{_firstPerson!.Id}");
    }

    /// <summary>
    /// Requests a person by their government identifier.
    /// </summary>
    [When("I request the person by government id")]
    public async Task WhenIRequestThePersonByGovernmentId()
    {
        _firstPerson.Should().NotBeNull();
        _lastResponse = await _client.GetAsync($"/people/government/{_firstPerson!.GovernmentId}");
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

        _lastResponse = await _client.PostAsJsonAsync("/people", request);
    }

    /// <summary>
    /// Creates a person with missing fields.
    /// </summary>
    [When("I create a person with missing fields")]
    public async Task WhenICreateAPersonWithMissingFields()
    {
        var request = new PersonRequest();
        _lastResponse = await _client.PostAsJsonAsync("/people", request);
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

        _lastResponse = await _client.PostAsJsonAsync("/people", request);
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

        _lastResponse = await _client.PutAsJsonAsync($"/people/{_createdPersonId}", request);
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

        _lastResponse = await _client.PutAsJsonAsync($"/people/{Guid.NewGuid()}", request);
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

        _lastResponse = await _client.PutAsJsonAsync($"/people/{_secondPerson.Id}", request);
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
        _lastResponse = await _client.DeleteAsync($"/people/{_createdPersonId}");
    }

    /// <summary>
    /// Attempts to delete a missing person.
    /// </summary>
    [When("I delete a missing person")]
    public async Task WhenIDeleteAMissingPerson()
    {
        _lastResponse = await _client.DeleteAsync($"/people/{Guid.NewGuid()}");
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
    /// Asserts the response contains paging link headers.
    /// </summary>
    [Then("the response should include paging link headers")]
    public void ThenTheResponseShouldIncludePagingLinkHeaders()
    {
        _lastResponse.Should().NotBeNull();
        _lastResponse!.Headers.Contains("Link").Should().BeTrue();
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
    /// Asserts the next scroll page starts after the previous page.
    /// </summary>
    [Then("the next page should start after the previous page")]
    public void ThenTheNextPageShouldStartAfterThePreviousPage()
    {
        _lastRowId.Should().NotBeNull();
        _lastPeople.Should().NotBeNull();

        if (_lastPeople!.Count > 0)
        {
            _lastPeople[0].RowId.Should().BeGreaterThan(_lastRowId!.Value);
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

        var response = await _client.GetAsync($"/people/{_createdPersonId}");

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
    /// Retrieves the first person from the scroll endpoint.
    /// </summary>
    private async Task<PersonResponse> GetFirstPersonAsync()
    {
        var response = await _client.GetAsync("/people?page-size=2");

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

        var response = await _client.PostAsJsonAsync("/people", request);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();

        var location = response.Headers.Location!;
        var getResponse = await _client.GetAsync(location);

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

        var response = await _client.GetAsync($"/people/{createdId}");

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
        public int RowId { get; init; }

        public Guid Id { get; init; }

        public string GivenName { get; init; } = string.Empty;

        public string FamilyName { get; init; } = string.Empty;

        public string GovernmentId { get; init; } = string.Empty;
    }
}
