using Example.Domain.Features.People.Repositories.Implementation;
using Example.Domain.Features.People.Repositories.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;

namespace Example.Domain.UnitTests.Features.People.Repositories.Implementation;

public class InMemoryWriteRepositoryTests
{
    [Fact]
    public async Task Create_Adds_Person()
    {
        var writeRepository = new InMemoryWriteRepository(new NullLogger<InMemoryWriteRepository>());
        var readRepository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());
        var person = new TestPerson
        {
            GivenName = "Alan",
            FamilyName = "Turing",
            GovernmentId = $"{Guid.NewGuid()}"
        };

        var id = await writeRepository.Create(person, TestContext.Current.CancellationToken);

        id.Should().NotBeNull();
        var result = await readRepository.RetrieveById(id.Value, TestContext.Current.CancellationToken);
        result.Should().NotBeNull();
        result.GovernmentId.Should().Be(person.GovernmentId);
    }

    [Fact]
    public async Task Update_Changes_Person()
    {
        var writeRepository = new InMemoryWriteRepository(new NullLogger<InMemoryWriteRepository>());
        var readRepository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());
        var person = new TestPerson
        {
            GivenName = "Grace",
            FamilyName = "Hopper",
            GovernmentId = $"{Guid.NewGuid()}"
        };

        var id = await writeRepository.Create(person, TestContext.Current.CancellationToken);

        var updated = new TestPerson
        {
            GivenName = "Grace",
            FamilyName = "Hopper-Updated",
            GovernmentId = person.GovernmentId
        };

        await writeRepository.Update(id!.Value, updated, TestContext.Current.CancellationToken);

        var result = await readRepository.RetrieveById(id.Value, TestContext.Current.CancellationToken);
        result.Should().NotBeNull();
        result.FamilyName.Should().Be("Hopper-Updated");
    }

    [Fact]
    public async Task Delete_Removes_Person()
    {
        var writeRepository = new InMemoryWriteRepository(new NullLogger<InMemoryWriteRepository>());
        var readRepository = new InMemoryReadRepository(new NullLogger<InMemoryReadRepository>());
        var person = new TestPerson
        {
            GivenName = "Edger",
            FamilyName = "Dijkstra",
            GovernmentId = $"{Guid.NewGuid()}"
        };

        var id = await writeRepository.Create(person, TestContext.Current.CancellationToken);

        await writeRepository.Delete(id!.Value, TestContext.Current.CancellationToken);

        var result = await readRepository.RetrieveById(id.Value, TestContext.Current.CancellationToken);
        result.Should().BeNull();
    }

    /// <summary>
    /// Ensures updating a missing person does not throw.
    /// </summary>
    [Fact]
    public async Task Update_WhenMissingId_DoesNotThrow()
    {
        var writeRepository = new InMemoryWriteRepository(new NullLogger<InMemoryWriteRepository>());
        var person = new TestPerson
        {
            GivenName = "Missing",
            FamilyName = "Person",
            GovernmentId = $"{Guid.NewGuid()}"
        };

        var action = async () => await writeRepository.Update(Guid.NewGuid(), person, TestContext.Current.CancellationToken);

        await action.Should().NotThrowAsync();
    }

    /// <summary>
    /// Ensures deleting a missing person does not throw.
    /// </summary>
    [Fact]
    public async Task Delete_WhenMissingId_DoesNotThrow()
    {
        var writeRepository = new InMemoryWriteRepository(new NullLogger<InMemoryWriteRepository>());

        var action = async () => await writeRepository.Delete(Guid.NewGuid(), TestContext.Current.CancellationToken);

        await action.Should().NotThrowAsync();
    }

    private sealed class TestPerson : IPerson
    {
        public string GivenName { get; init; } = string.Empty;

        public string FamilyName { get; init; } = string.Empty;

        public string GovernmentId { get; init; } = string.Empty;
    }
}
