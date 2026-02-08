namespace Example.Api.Features.People.Constants;

/// <summary>
/// Defines the named routes for person API endpoints used for routing and link generation.
/// </summary>
internal static class RouteNames
{
    /// <summary>
    /// Named route for listing all people.
    /// </summary>
    internal const string ListByScrolling = nameof(ListByScrolling);

    /// <summary>
    /// Named route for listing all people.
    /// </summary>
    internal const string ListByPaging = nameof(ListByPaging);

    /// <summary>
    /// Named route for retrieving a person by ID.
    /// </summary>
    internal const string GetById = nameof(GetById);

    /// <summary>
    /// Named route for retrieving a person by government ID.
    /// </summary>
    internal const string GetByGovernmentId = nameof(GetByGovernmentId);

    /// <summary>
    /// Named route for creating a new person.
    /// </summary>
    internal const string Create = nameof(Create);

    /// <summary>
    /// Named route for updating an existing person.
    /// </summary>
    internal const string Update = nameof(Update);

    /// <summary>
    /// Named route for deleting a person.
    /// </summary>
    internal const string Delete = nameof(Delete);
}