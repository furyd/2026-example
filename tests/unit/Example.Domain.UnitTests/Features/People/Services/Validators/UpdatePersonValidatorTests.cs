using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using Example.Domain.Features.People.Services.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Example.Domain.UnitTests.Features.People.Services.Validators;

public class UpdatePersonValidatorTests
{
    [Fact]
    public async Task Validate_WhenGovernmentIdBelongsToAnotherPerson_ReturnsError()
    {
        var existing = new Person
        {
            Id = Guid.NewGuid(),
            GivenName = "Existing",
            FamilyName = "Person",
            GovernmentId = "GOV-1"
        };
        var repository = new StubPeopleReadRepository(existing);
        var validator = new UpdatePersonValidator(repository);
        var request = (Id: Guid.NewGuid(), Person: (IPerson)new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "GOV-1" });

        var result = await validator.TestValidateAsync(request, cancellationToken: TestContext.Current.CancellationToken);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public async Task Validate_WhenGovernmentIdBelongsToSamePerson_ReturnsSuccess()
    {
        var id = Guid.NewGuid();
        var existing = new Person
        {
            Id = id,
            GivenName = "Existing",
            FamilyName = "Person",
            GovernmentId = "GOV-2"
        };
        var repository = new StubPeopleReadRepository(existing);
        var validator = new UpdatePersonValidator(repository);
        var request = (Id: id, Person: (IPerson)new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "GOV-2" });

        var result = await validator.TestValidateAsync(request, cancellationToken: TestContext.Current.CancellationToken);

        result.IsValid.Should().BeTrue();
    }

    private sealed class StubPeopleReadRepository(Person? existing) : IPeopleReadRepository
    {
        public Task<List<Person>> Scroll(int? rowId, int pageSize, CancellationToken cancellationToken = default)
            => Task.FromResult<List<Person>>([]);

        public Task<PagingPeople> Page(IPageParameters parameters, CancellationToken cancellationToken = default)
            => Task.FromResult(new PagingPeople { CurrentPage = 1, PageSize = 1, PageCount = 1, Results = [] });

        public Task<Person?> RetrieveById(Guid key, CancellationToken cancellationToken = default)
            => Task.FromResult<Person?>(null);

        public Task<Person?> RetrieveById(string key, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(existing is not null && existing.GovernmentId == key ? existing : null);
        }
    }

    private sealed class TestPerson : IPerson
    {
        public string GivenName { get; init; } = string.Empty;

        public string FamilyName { get; init; } = string.Empty;

        public string GovernmentId { get; init; } = string.Empty;
    }
}
