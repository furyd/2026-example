namespace Example.Api.Features.People.Constants;

/// <summary>
/// Defines the URL route patterns for people API endpoints.
/// </summary>
internal static class Routes
{
    /// <summary>
    /// Base route segment for all people endpoints.
    /// </summary>
    private const string Root = "people";

    /// <summary>
    /// Route pattern for listing all people.
    /// </summary>
    internal const string ListByScrolling = Root;

    /// <summary>
    /// Route pattern for listing all people.
    /// </summary>
    internal const string ListByPaging = Root + "/page/{pageNumber:int?}";

    /// <summary>
    /// Route pattern for retrieving a person by ID.
    /// </summary>
    internal const string GetById = Root + "/{id:guid}";

    /// <summary>
    /// Route pattern for retrieving a person by government ID.
    /// </summary>
    internal const string GetByGovernmentId = Root + "/government/{governmentId}";

    /// <summary>
    /// Route pattern for creating a new person.
    /// </summary>
    internal const string Create = Root;

    /// <summary>
    /// Route pattern for updating an existing person.
    /// </summary>
    internal const string Update = GetById;

    /// <summary>
    /// Route pattern for deleting a person.
    /// </summary>
    internal const string Delete = GetById;
}