using System.Diagnostics.CodeAnalysis;
using Example.Domain.Features.People.Repositories.Interfaces;

namespace Example.Domain.Features.People.Repositories.Models;

/// <summary>
/// Concrete person entity persisted by the repository.
/// </summary>
[ExcludeFromCodeCoverage]
public class Person : IPerson
{
    /// <summary>
    /// Creates a new person entity from the public person interface.
    /// </summary>
    /// <param name="rowId">The internal row identifier.</param>
    /// <param name="id">The public identifier.</param>
    /// <param name="person">The person data to copy.</param>
    internal static Person Create(
        int rowId,
        Guid id,
        IPerson person)
    {
        return new Person
        {
            RowId = rowId,
            Id = id,
            GivenName = person.GivenName,
            FamilyName = person.FamilyName,
            GovernmentId = person.GovernmentId,
            CreatedAt = DateTime.UtcNow,
            LastUpdatedAt = DateTime.UtcNow
        };
    }

    /// <summary>
    /// Gets or sets the internal row identifier.
    /// </summary>
    public int RowId { get; set; }

    /// <summary>
    /// Gets or sets the public identifier.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the given name.
    /// </summary>
    public required string GivenName { get; set; }

    /// <summary>
    /// Gets or sets the family name.
    /// </summary>
    public required string FamilyName { get; set; }

    /// <summary>
    /// Gets or sets the government-issued identifier.
    /// </summary>
    public required string GovernmentId { get; set; }

    /// <summary>
    /// Gets or sets the creation timestamp in UTC.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the last update timestamp in UTC.
    /// </summary>
    public DateTime LastUpdatedAt { get; set; }
}