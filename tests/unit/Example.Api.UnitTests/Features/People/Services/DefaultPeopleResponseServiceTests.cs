using Example.Api.Features.People.Services.Implementation;
using Example.Api.Models;
using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using FluentAssertions;
using Microsoft.AspNetCore.DataProtection;

namespace Example.Api.UnitTests.Features.People.Services;

public class DefaultPeopleResponseServiceTests
{
    private const string ScrollTokenPurpose = "scroll-token";

    [Fact]
    public async Task RetrieveById_WhenMissing_ReturnsNull()
    {
        var repository = new StubPeopleReadRepository(personByGuid: null);
        var service = CreateService(repository);

        var result = await service.RetrieveById(Guid.NewGuid(), CancellationToken.None);

        result.Should().BeNull();
    }

    [Fact]
    public async Task RetrieveById_WhenFound_ReturnsResponseModel()
    {
        var person = CreatePerson(1, "Ada", "Lovelace", "GOV-1");
        var repository = new StubPeopleReadRepository(personByGuid: person);
        var service = CreateService(repository);

        var result = await service.RetrieveById(person.Id, CancellationToken.None);

        result.Should().NotBeNull();
        result.Id.Should().Be(person.Id);
        result.GivenName.Should().Be(person.GivenName);
        result.FamilyName.Should().Be(person.FamilyName);
        result.GovernmentId.Should().Be(person.GovernmentId);
    }

    [Fact]
    public async Task Page_WhenEmptyResults_ReturnsEmptyResponse()
    {
        var repository = new StubPeopleReadRepository(pageResults: CreatePageResults([]));
        var service = CreateService(repository);

        var result = await service.Page(new PageParameters(), CancellationToken.None);

        result.Results.Should().BeEmpty();
    }

    [Fact]
    public async Task Page_WhenResultsExist_ReturnsMappedResponse()
    {
        var person = CreatePerson(1, "Grace", "Hopper", "GOV-2");
        var repository = new StubPeopleReadRepository(pageResults: CreatePageResults([person]));
        var service = CreateService(repository);

        var result = await service.Page(new PageParameters(2, 5), CancellationToken.None);

        result.CurrentPage.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.PageCount.Should().Be(3);
        result.Results.Should().ContainSingle();
        result.Results[0].GivenName.Should().Be(person.GivenName);
        result.Results[0].FamilyName.Should().Be(person.FamilyName);
        result.Results[0].GovernmentId.Should().Be(person.GovernmentId);
    }

    [Fact]
    public async Task Scroll_WhenNoResults_ReturnsEmptyResponse()
    {
        var repository = new StubPeopleReadRepository(scrollResults: []);
        var service = CreateService(repository);

        var result = await service.Scroll(new ScrollParameters(), CancellationToken.None);

        result.Results.Should().BeEmpty();
        result.Token.Should().BeNull();
    }

    [Fact]
    public async Task Scroll_WhenTokenProvided_UsesRowIdAndReturnsNewToken()
    {
        var provider = DataProtectionProvider.Create("Example.Api.UnitTests");
        var protector = provider.CreateProtector(ScrollTokenPurpose);
        var token = protector.Protect("10");
        var results = new List<Person>
        {
            CreatePerson(11, "Alan", "Turing", "GOV-3"),
            CreatePerson(12, "Edsger", "Dijkstra", "GOV-4")
        };
        var repository = new StubPeopleReadRepository(scrollResults: results);
        var service = CreateService(repository, provider);

        var result = await service.Scroll(new ScrollParameters(5, token), CancellationToken.None);

        repository.LastRowId.Should().Be(10);
        repository.LastPageSize.Should().Be(5);
        var returnedToken = result.Token;
        returnedToken.Should().NotBeNull();
        var unprotected = protector.Unprotect(returnedToken);
        unprotected.Should().Be("12");
    }

    [Fact]
    public async Task Page_WhenCalled_PassesParametersToRepository()
    {
        var repository = new StubPeopleReadRepository();
        var service = CreateService(repository);
        var parameters = new PageParameters(3, 25);

        await service.Page(parameters, CancellationToken.None);

        repository.LastPageParameters.Should().NotBeNull();
        repository.LastPageParameters!.PageNumber.Should().Be(3);
        repository.LastPageParameters.PageSize.Should().Be(25);
    }

    [Fact]
    public async Task Scroll_WhenTokenUnprotectsToNonInteger_UsesNullRowId()
    {
        var provider = DataProtectionProvider.Create("Example.Api.UnitTests");
        var protector = provider.CreateProtector(ScrollTokenPurpose);
        var token = protector.Protect("not-an-int");
        var results = new List<Person>
        {
            CreatePerson(20, "Anita", "Borg", "GOV-5")
        };
        var repository = new StubPeopleReadRepository(scrollResults: results);
        var service = CreateService(repository, provider);

        var result = await service.Scroll(new ScrollParameters(5, token), CancellationToken.None);

        repository.LastRowId.Should().BeNull();
        result.Results.Should().ContainSingle();
    }

    private static DefaultPeopleResponseService CreateService(
        IPeopleReadRepository repository,
        IDataProtectionProvider? provider = null)
    {
        var dataProtectionProvider = provider ?? DataProtectionProvider.Create("Example.Api.UnitTests");
        return new DefaultPeopleResponseService(repository, dataProtectionProvider);
    }

    private static Person CreatePerson(int rowId, string givenName, string familyName, string governmentId)
    {
        return new Person
        {
            RowId = rowId,
            Id = Guid.NewGuid(),
            GivenName = givenName,
            FamilyName = familyName,
            GovernmentId = governmentId,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = DateTime.UtcNow
        };
    }

    private static PagingPeople CreatePageResults(List<Person> people)
    {
        return new PagingPeople
        {
            CurrentPage = 2,
            PageSize = 5,
            PageCount = 3,
            Results = people
        };
    }

    private sealed class StubPeopleReadRepository(
        List<Person>? scrollResults = null,
        PagingPeople? pageResults = null,
        Person? personByGuid = null,
        Person? personByString = null) : IPeopleReadRepository
    {
        private readonly List<Person> _scrollResults = scrollResults ?? [];
        private readonly PagingPeople _pageResults = pageResults ?? CreatePageResults([]);

        public int? LastRowId { get; private set; }

        public int LastPageSize { get; private set; }

        public IPageParameters? LastPageParameters { get; private set; }

        public Task<List<Person>> Scroll(int? rowId, int pageSize, CancellationToken cancellationToken = default)
        {
            LastRowId = rowId;
            LastPageSize = pageSize;
            return Task.FromResult(_scrollResults);
        }

        public Task<PagingPeople> Page(IPageParameters parameters, CancellationToken cancellationToken = default)
        {
            LastPageParameters = parameters;
            return Task.FromResult(_pageResults);
        }

        public Task<Person?> RetrieveById(Guid key, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(personByGuid);
        }

        public Task<Person?> RetrieveById(string key, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(personByString);
        }
    }
}
