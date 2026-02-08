using Example.Api.CustomResults;
using Example.Domain.Abstractions.Repositories.Interfaces;
using FluentValidation;
using OneOf;
using OneOf.Types;

namespace Example.Api.Processors;

/// <summary>
/// Centralized request processing utilities for handling API operations with consistent response patterns.
/// </summary>
internal static class ResponseProcessor
{
    /// <summary>
    /// Processes a query operation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TOutput">The type of the query result.</typeparam>
    /// <param name="task">The task that retrieves the query result.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 404 if null, 204 if empty list, or 200 with data.</returns>
    internal static async Task<IResult> Query<TOutput>(
        Task<TOutput?> task,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var result = await task.WaitAsync(cancellationToken);

        if (result is null)
        {
            ResponseProcessorLogger.LogQueryResultNotFound(
                logger,
                typeof(TOutput).Name);
            return Results.NotFound();
        }

        ResponseProcessorLogger.LogQueryResultSuccess(
            logger,
            typeof(TOutput).Name);
        return Results.Ok(result);
    }

    /// <summary>
    /// Processes a scroll operation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TScrollResults">The scroll results type containing token and data.</typeparam>
    /// <typeparam name="TOutput">The type of entities in the results.</typeparam>
    /// <param name="taskFactory">The task that retrieves the scroll results.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 204 if empty or 200 with data and continuation token.</returns>
    internal static async Task<IResult> Scroll<TScrollResults, TOutput>(
        Func<Task<OneOf<TScrollResults, Exception>>> taskFactory,
        ILogger logger,
        CancellationToken cancellationToken = default)
    where TScrollResults : IScrollResults<TOutput>
    {
        var result = await taskFactory().WaitAsync(cancellationToken);

        if (result.IsT1)
        {
            return ProcessException(result.AsT1);
        }

        ResponseProcessorLogger.LogQueryResultSuccess(
            logger,
            typeof(TOutput).Name);
        return ScrollResult<TOutput>.Ok(result.AsT0);
    }

    /// <summary>
    /// Processes a page operation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TPageResults">The page results type containing items and metadata.</typeparam>
    /// <typeparam name="TOutput">The type of entities in the results.</typeparam>
    /// <param name="taskFactory">The task that retrieves the page results.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 204 if empty or 200 with data and paging links.</returns>
    internal static async Task<IResult> Page<TPageResults, TOutput>(
        Func<Task<OneOf<TPageResults, Exception>>> taskFactory,
        ILogger logger,
        CancellationToken cancellationToken = default)
    where TPageResults : IPageResults<TOutput>
    {
        var result = await taskFactory().WaitAsync(cancellationToken);

        if (result.IsT1)
        {
            return ProcessException(result.AsT1);
        }

        ResponseProcessorLogger.LogQueryResultSuccess(
            logger,
            typeof(TOutput).Name);
        return PageResult<TOutput>.Ok(result.AsT0);
    }

    /// <summary>
    /// Processes a delete operation and returns a 204 No Content result.
    /// </summary>
    /// <param name="taskFactory">A factory function that creates the delete task.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP 204 No Content result.</returns>
    internal static async Task<IResult> Delete(
        Func<Task> taskFactory,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        ResponseProcessorLogger.LogDeleteOperationStarting(
            logger);
        await taskFactory().WaitAsync(cancellationToken);
        ResponseProcessorLogger.LogDeleteOperationCompleted(
            logger);

        return Results.NoContent();
    }

    /// <summary>
    /// Processes an update operation with validation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TModel">The type of the model to validate and update.</typeparam>
    /// <param name="validator">The validator for the model.</param>
    /// <param name="model">The model to validate and update.</param>
    /// <param name="taskFactory">A factory function that performs the update and returns a domain result.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 400 with validation errors or 204 No Content on success.</returns>
    internal static async Task<IResult> Update<TModel>(
        IValidator<TModel> validator,
        TModel model,
        Func<Task<OneOf<None, Exception>>> taskFactory,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var validate = await validator.ValidateAsync(
            model,
            cancellationToken);

        if (!validate.IsValid)
        {
            ResponseProcessorLogger.LogValidationFailed(
                logger,
                typeof(TModel).Name,
                validate.Errors.Count);
            return Results.ValidationProblem(validate.ToDictionary());
        }

        ResponseProcessorLogger.LogUpdateOperationStarting(
            logger,
            typeof(TModel).Name);
        var result = await taskFactory().WaitAsync(cancellationToken);

        if (result.IsT1)
        {
            return ProcessException(result.AsT1);
        }

        ResponseProcessorLogger.LogUpdateOperationCompleted(
            logger,
            typeof(TModel).Name);

        return Results.NoContent();
    }

    /// <summary>
    /// Processes a create operation with validation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TOutput">The type of the created entity's identifier.</typeparam>
    /// <typeparam name="TModel">The type of the model to validate and create.</typeparam>
    /// <param name="validator">The validator for the model.</param>
    /// <param name="model">The model to validate and create.</param>
    /// <param name="routeName">The name of the route for the created resource.</param>
    /// <param name="taskFactory">A factory function that creates the creation task.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 400 with validation errors or 201 Created with location header on success.</returns>
    internal static async Task<IResult> Create<TOutput, TModel>(
        IValidator<TModel> validator,
        TModel model,
        string routeName,
        Func<Task<OneOf<TOutput, Exception>>> taskFactory,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var validate = await validator.ValidateAsync(
            model,
            cancellationToken);

        if (!validate.IsValid)
        {
            ResponseProcessorLogger.LogValidationFailed(
                logger,
                typeof(TModel).Name,
                validate.Errors.Count);
            return Results.ValidationProblem(validate.ToDictionary());
        }

        ResponseProcessorLogger.LogCreateOperationStarting(
            logger,
            typeof(TModel).Name);
        var result = await taskFactory().WaitAsync(cancellationToken);

        if (result.IsT1)
        {
            return ProcessException(result.AsT1);
        }

        ResponseProcessorLogger.LogCreateOperationCompleted(
            logger,
            typeof(TModel).Name);

        return Results.CreatedAtRoute(
            routeName,
            new { id = result.AsT0 });
    }

    private static IResult ProcessException(Exception exception)
    {
        if (exception is not ValidationException validationException)
        {
            return Results.InternalServerError();
        }

        var dictionary = validationException.Errors
            .GroupBy(failure => failure.PropertyName)
            .ToDictionary(
                grouping => grouping.Key,
                grouping => grouping.Select(failure => failure.ErrorMessage).ToArray()
            );

        return Results.ValidationProblem(dictionary);
    }
}