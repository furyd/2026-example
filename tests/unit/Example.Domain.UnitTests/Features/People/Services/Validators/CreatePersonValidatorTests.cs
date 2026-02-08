using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using Example.Domain.Features.People.Services.Validators;
using FluentAssertions;
using FluentValidation.TestHelper;

namespace Example.Domain.UnitTests.Features.People.Services.Validators;

public class CreatePersonValidatorTests
{
    [Fact]
    public async Task Validate_WhenGovernmentIdExists_ReturnsError()
    {
        var existing = new Person { Id = Guid.NewGuid(), GivenName = "A", FamilyName = "B", GovernmentId = "123" };
        var repository = new StubPeopleReadRepository(existing);
        var validator = new CreatePersonValidator(repository);
        var person = new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "123" };

        var result = await validator.TestValidateAsync(person, cancellationToken: TestContext.Current.CancellationToken);

        result.IsValid.Should().BeFalse();
        result.ShouldHaveValidationErrorFor(model => model.GovernmentId);
    }

    [Fact]
    public async Task Validate_WhenGovernmentIdUnique_ReturnsSuccess()
    {
        var repository = new StubPeopleReadRepository(null);
        var validator = new CreatePersonValidator(repository);
        var person = new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "999" };

        var result = await validator.TestValidateAsync(person, cancellationToken: TestContext.Current.CancellationToken);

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
