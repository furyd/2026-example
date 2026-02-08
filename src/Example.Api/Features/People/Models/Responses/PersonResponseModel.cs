using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Repositories.Models;

namespace Example.Api.Features.People.Models.Responses;

/// <summary>
/// Represents a person response model exposed by the API.
/// </summary>
/// <param name="person">The domain person to map.</param>
public class PersonResponseModel(
    Person person) : IPerson
{
    /// <summary>
    /// Gets or sets the unique identifier of the person.
    /// </summary>
    public Guid Id { get; set; } = person.Id;

    /// <inheritdoc />
    public string GivenName { get; } = person.GivenName;

    /// <inheritdoc />
    public string FamilyName { get; } = person.FamilyName;

    /// <inheritdoc />
    public string GovernmentId { get; } = person.GovernmentId;
}