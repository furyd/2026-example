using System.Collections.Concurrent;
using Bogus;

namespace Example.Api.BehaviourTests.Support.Repositories;

/// <summary>
/// Provides isolated in-memory storage for integration test repositories.
/// </summary>
internal sealed class TestPeopleDataStore
{
    private int _rowId;

    /// <summary>
    /// Gets the in-memory map of people keyed by public identifier.
    /// </summary>
    internal ConcurrentDictionary<Guid, Example.Domain.Features.People.Repositories.Models.Person> People { get; } = new();

    /// <summary>
    /// Seeds the store with deterministic sample data.
    /// </summary>
    internal void Seed()
    {
        if (!People.IsEmpty)
        {
            return;
        }

        var faker = new Faker<Example.Domain.Features.People.Repositories.Models.Person>()
            .RuleFor(person => person.RowId, _ => GetNextRowId())
            .RuleFor(person => person.Id, _ => Guid.NewGuid())
            .RuleFor(person => person.GivenName, fakerInstance => fakerInstance.Name.FirstName())
            .RuleFor(person => person.FamilyName, fakerInstance => fakerInstance.Name.LastName())
            .RuleFor(person => person.GovernmentId, fakerInstance => fakerInstance.Random.Replace("###-##-####"))
            .RuleFor(person => person.CreatedAt, fakerInstance => fakerInstance.Date.Past(5))
            .RuleFor(person => person.LastUpdatedAt, fakerInstance => fakerInstance.Date.Recent(30));

        foreach (var person in faker.Generate(100))
        {
            People[person.Id] = person;
        }
    }

    /// <summary>
    /// Reserves the next row identifier for a person.
    /// </summary>
    /// <returns>The next row identifier.</returns>
    internal int GetNextRowId()
    {
        return Interlocked.Increment(ref _rowId);
    }
}
