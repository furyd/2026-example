using Example.Api.Features.People.Constants;
using Example.Api.Features.People.Controllers;
using Example.Api.Features.People.Filters;
using Example.Api.Features.People.Models.Requests;
using Example.Api.Features.People.Services.Implementation;
using Example.Api.Features.People.Services.Interfaces;
using Example.Api.Features.People.Validators;
using Example.Api.Filters;
using Example.Domain.Features.People.Repositories.Implementation;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Services.Implementation;
using Example.Domain.Features.People.Services.Interfaces;
using Example.Domain.Features.People.Services.Validators;

namespace Example.Api.Features.People;

/// <summary>
/// Configures dependency injection and endpoint mappings for people features.
/// </summary>
internal static class ComposeDependencies
{
    /// <summary>
    /// Registers people feature services for dependency injection.
    /// </summary>
    /// <param name="services">The service collection to register with.</param>
    internal static void RegisterPeopleFeatureServices(this IServiceCollection services)
    {
        services.AddSingleton<IPeopleReadRepository, InMemoryReadRepository>();
        services.AddSingleton<IPeopleWriteRepository, InMemoryWriteRepository>();
        services.AddSingleton<IPeopleService, DefaultPeopleService>();
        services.AddSingleton<IPeopleResponseService, DefaultPeopleResponseService>();
        services.AddSingleton<PersonRequestValidator>();
        services.AddSingleton<CreatePersonValidator>();
        services.AddSingleton<UpdatePersonValidator>();
    }

    /// <summary>
    /// Maps people API endpoints to the web application.
    /// </summary>
    /// <param name="app">The web application to add endpoints to.</param>
    internal static void AddPeople(this WebApplication app)
    {
        app.MapGet(
            Routes.ListByScrolling,
            Queries.Scroll)
            .WithName(RouteNames.ListByScrolling)
            .WithTags("People")
            .WithSummary("Retrieve all people via scrolling")
            .WithDescription("Returns a scrolling list of all people in the system.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status204NoContent)
            .AddEndpointFilter<ScrollingValidationFilter>();

        app.MapGet(
            Routes.ListByPaging,
            Queries.Page)
            .WithName(RouteNames.ListByPaging)
            .WithTags("People")
            .WithSummary("Retrieve all people via paging")
            .WithDescription("Returns a paged list of all people in the system.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status204NoContent)
            .AddEndpointFilter<PagingValidationFilter>();

        app.MapGet(
            Routes.GetById,
            Queries.GetById)
            .WithName(RouteNames.GetById)
            .WithTags("People")
            .WithSummary("Retrieve a person by ID")
            .WithDescription("Returns a single person matching the specified unique identifier.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapGet(
            Routes.GetByGovernmentId,
            Queries.GetByGovernmentId)
            .WithName(RouteNames.GetByGovernmentId)
            .WithTags("People")
            .WithSummary("Retrieve a person by government ID")
            .WithDescription("Returns a single person matching the specified government identifier.")
            .Produces(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound);

        app.MapPost(
            Routes.Create,
            Commands.Create)
            .WithName(RouteNames.Create)
            .WithTags("People")
            .WithSummary("Create a new person")
            .WithDescription("Creates a new person with the provided information.")
            .Accepts<PersonRequest>(System.Net.Mime.MediaTypeNames.Application.Json)
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .AddEndpointFilter<ValidationFilter>();

        app.MapPut(
            Routes.Update,
            Commands.Update)
            .WithName(RouteNames.Update)
            .WithTags("People")
            .WithSummary("Update an existing person")
            .WithDescription("Updates the person with the specified ID using the provided information.")
            .Accepts<PersonRequest>(System.Net.Mime.MediaTypeNames.Application.Json)
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .AddEndpointFilter<ValidationFilter>();

        app.MapDelete(
            Routes.Delete,
            Commands.Delete)
            .WithName(RouteNames.Delete)
            .WithTags("People")
            .WithSummary("Delete a person")
            .WithDescription("Deletes the person with the specified ID from the system.")
            .Produces(StatusCodes.Status204NoContent);
    }
}