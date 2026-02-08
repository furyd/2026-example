using Example.Api.Features.People.Constants;
using Example.Api.Features.People.Models.Requests;
using Example.Api.Features.People.Validators;
using Example.Api.Processors;
using Example.Domain.Features.People.Repositories.Interfaces;
using Example.Domain.Features.People.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Example.Api.Features.People.Controllers;

/// <summary>
/// Write actions for managing people.
/// </summary>
internal static class Commands
{
    /// <summary>
    /// Creates a new person.
    /// </summary>
    internal static async Task<IResult> Create(
        [FromServices] IPeopleService service,
        [FromServices] PersonRequestValidator validator,
        [FromServices] ILoggerFactory loggerFactory,
        [FromBody] PersonRequest person,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Create(
                validator,
                person,
                RouteNames.GetById,
                () => service.Create(
                    person,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Commands)),
                cancellationToken);
    }

    /// <summary>
    /// Updates an existing person.
    /// </summary>
    internal static async Task<IResult> Update(
        [FromServices] IPeopleService service,
        [FromServices] PersonRequestValidator validator,
        [FromServices] ILoggerFactory loggerFactory,
        [FromRoute] Guid id,
        [FromBody] PersonRequest person,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Update(
                validator,
                person,
                () => service.Update(
                    id,
                    person,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Commands)),
                cancellationToken);
    }

    /// <summary>
    /// Deletes a person.
    /// </summary>
    internal static async Task<IResult> Delete(
        [FromServices] IPeopleWriteRepository repository,
        [FromServices] ILoggerFactory loggerFactory,
        [FromRoute] Guid id,
        CancellationToken cancellationToken = default)
    {
        return await ResponseProcessor
            .Delete(
                async () => await repository.Delete(
                    id,
                    cancellationToken),
                loggerFactory.CreateLogger(nameof(Commands)),
                cancellationToken);
    }
}