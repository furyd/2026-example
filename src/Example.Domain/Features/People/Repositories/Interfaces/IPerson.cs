namespace Example.Domain.Features.People.Repositories.Interfaces;

/// <summary>
/// Represents the public shape of a person used by the API and domain.
/// </summary>
public interface IPerson
{
    /// <summary>
    /// Gets the person's given name.
    /// </summary>
    string GivenName { get; }

    /// <summary>
    /// Gets the person's family name.
    /// </summary>
    string FamilyName { get; }

    /// <summary>
    /// Gets the person's government-issued identifier.
    /// </summary>
    string GovernmentId { get; }
}