using Example.Domain.Features.People.Repositories.Interfaces;

namespace Example.Api.Features.People.Models.Requests;

/// <inheritdoc/>
public class PersonRequest : IPerson
{
    /// <inheritdoc/>
    public string GivenName { get; set; } = string.Empty;

    /// <inheritdoc/>
    public string FamilyName { get; set; } = string.Empty;

    /// <inheritdoc/>
    public string GovernmentId { get; set; } = string.Empty;
}