using Example.Domain.Abstractions.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;
using Example.Domain.Features.People.Services.Implementation;
using Example.Domain.Features.People.Services.Validators;
using FluentAssertions;
using FluentValidation;

namespace Example.Domain.UnitTests.Features.People.Services.Implementation;

public class DefaultPeopleServiceTests
{
    [Fact]
    public async Task Create_WhenValidationFails_ReturnsValidationException()
    {
        var readRepository = new StubPeopleReadRepository(new Person { Id = Guid.NewGuid(), GivenName = "A", FamilyName = "B", GovernmentId = "GOV-1" });
        var writeRepository = new StubPeopleWriteRepository();
        var createValidator = new CreatePersonValidator(readRepository);
        var updateValidator = new UpdatePersonValidator(readRepository);
        var service = new DefaultPeopleService(writeRepository, createValidator, updateValidator);
        var person = new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "GOV-1" };

        var result = await service.Create(person, CancellationToken.None);

        result.IsT1.Should().BeTrue();
        result.AsT1.Should().BeOfType<ValidationException>();
    }

    [Fact]
    public async Task Create_WhenValid_ReturnsId()
    {
        var readRepository = new StubPeopleReadRepository(null);
        var writeRepository = new StubPeopleWriteRepository();
        var createValidator = new CreatePersonValidator(readRepository);
        var updateValidator = new UpdatePersonValidator(readRepository);
        var service = new DefaultPeopleService(writeRepository, createValidator, updateValidator);
        var person = new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "GOV-2" };

        var result = await service.Create(person, CancellationToken.None);

        result.IsT0.Should().BeTrue();
        result.AsT0.Should().Be(writeRepository.CreatedId);
    }

    [Fact]
    public async Task Update_WhenValidationFails_ReturnsValidationException()
    {

        var existing = new Person { Id = Guid.NewGuid(), GivenName = "A", FamilyName = "B", GovernmentId = "GOV-3" };
        var readRepository = new StubPeopleReadRepository(existing);
        var writeRepository = new StubPeopleWriteRepository();
        var createValidator = new CreatePersonValidator(readRepository);
        var updateValidator = new UpdatePersonValidator(readRepository);
        var service = new DefaultPeopleService(writeRepository, createValidator, updateValidator);
        var person = new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "GOV-3" };

        var result = await service.Update(Guid.NewGuid(), person, CancellationToken.None);

        result.IsT1.Should().BeTrue();
        result.AsT1.Should().BeOfType<ValidationException>();
    }

    [Fact]
    public async Task Update_WhenValid_UpdatesRepository()
    {
        var id = Guid.NewGuid();
        var existing = new Person { Id = id, GivenName = "A", FamilyName = "B", GovernmentId = "GOV-4" };
        var readRepository = new StubPeopleReadRepository(existing);
        var writeRepository = new StubPeopleWriteRepository();
        var createValidator = new CreatePersonValidator(readRepository);
        var updateValidator = new UpdatePersonValidator(readRepository);
        var service = new DefaultPeopleService(writeRepository, createValidator, updateValidator);
        var person = new TestPerson { GivenName = "A", FamilyName = "B", GovernmentId = "GOV-4" };

        var result = await service.Update(id, person, CancellationToken.None);

        result.IsT0.Should().BeTrue();
        writeRepository.Updated.Should().BeTrue();
        writeRepository.UpdatedId.Should().Be(id);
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
            => Task.FromResult(existing is not null && existing.GovernmentId == key ? existing : null);
    }

    private sealed class StubPeopleWriteRepository : IPeopleWriteRepository
    {
        public Guid CreatedId { get; } = Guid.NewGuid();

        public bool Updated { get; private set; }

        public Guid UpdatedId { get; private set; }

        public Task<Guid?> Create(IPerson model, CancellationToken cancellationToken = default)
            => Task.FromResult<Guid?>(CreatedId);

        public Task Update(Guid key, IPerson model, CancellationToken cancellationToken = default)
        {
            Updated = true;
            UpdatedId = key;
            return Task.CompletedTask;
        }

        public Task Delete(Guid key, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }

    private sealed class TestPerson : IPerson
    {
        public string GivenName { get; init; } = string.Empty;

        public string FamilyName { get; init; } = string.Empty;

        public string GovernmentId { get; init; } = string.Empty;
    }
}
