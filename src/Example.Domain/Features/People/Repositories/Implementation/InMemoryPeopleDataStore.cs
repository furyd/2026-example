using System.Collections.Concurrent;
using Bogus;

namespace Example.Domain.Features.People.Repositories.Implementation;

/// <summary>
/// In-memory storage for people used by repository implementations.
/// </summary>
internal static class InMemoryPeopleDataStore
{
    /// <summary>
    /// Internal row identifier counter.
    /// </summary>
    internal static int RowId;

    /// <summary>
    /// In-memory map of people keyed by public identifier.
    /// </summary>
    internal static ConcurrentDictionary<Guid, Example.Domain.Features.People.Repositories.Models.Person> People { get; } = new();

    /// <summary>
    /// Seeds the in-memory data store with sample data.
    /// </summary>
    static InMemoryPeopleDataStore()
    {
        var faker = new Faker<Example.Domain.Features.People.Repositories.Models.Person>()
            .RuleFor(
                p => p.RowId,
                _ => Interlocked.Increment(ref RowId))
            .RuleFor(
                p => p.Id,
                _ => Guid.NewGuid())
            .RuleFor(
                p => p.GivenName,
                f => f.Name.FirstName())
            .RuleFor(
                p => p.FamilyName,
                f => f.Name.LastName())
            .RuleFor(
                p => p.GovernmentId,
                f => f.Random.Replace("###-##-####"))
            .RuleFor(
                p => p.CreatedAt,
                f => f.Date.Past(5));

        foreach (var person in faker.Generate(100))
        {
            People[person.Id] = person;
        }

    }
}