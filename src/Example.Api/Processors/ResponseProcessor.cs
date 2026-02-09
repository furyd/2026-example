using Example.Api.Abstractions;
using Example.Api.CustomResults;
using Example.Domain.Abstractions.Services.Interfaces;
using FluentValidation;

namespace Example.Api.Processors;

/// <summary>
/// Centralized request processing utilities for handling API operations with consistent response patterns.
/// </summary>
internal static class ResponseProcessor
{
    /// <summary>
    /// Processes a query operation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TKey">The type of the identifying key.</typeparam>
    /// <typeparam name="TOutput">The type of the query result.</typeparam>
    /// <param name="id">The id of the item to retrieve.</param>
    /// <param name="service">The service handling the retrieval.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 404 if null, 204 if empty list, or 200 with data.</returns>
    internal static async Task<IResult> Query<TKey, TOutput>(
        TKey id,
        IRetrieveById<TKey, TOutput> service,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        var result = await service.RetrieveById(id, cancellationToken);

        if (result is null)
        {
            ResponseProcessorLogger.LogQueryResultNotFound(logger, typeof(TOutput).Name);
            return Results.NotFound();
        }

        ResponseProcessorLogger.LogQueryResultSuccess(logger, typeof(TOutput).Name);
        return Results.Ok(result);
    }

    /// <summary>
    /// Processes a scroll operation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TScrollResults">The scroll results type containing token and data.</typeparam>
    /// <typeparam name="TOutput">The type of entities in the results.</typeparam>
    /// <param name="pageSize">Size of page.</param>
    /// <param name="token">Optional continuation token, returns first set of records if null.</param>
    /// <param name="service">Service handling the scrolling.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 204 if empty or 200 with data and continuation token.</returns>
    internal static async Task<IResult> Scroll<TScrollResults, TOutput>(
        int pageSize,
        string? token,
        IScroll<TScrollResults> service,
        ILogger logger,
        CancellationToken cancellationToken = default)
    where TScrollResults : IScrollResults<TOutput>
    {
        var result = await service.Scroll(pageSize, token, cancellationToken);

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
    /// <param name="pageNumber">Number of page to retrieve.</param>
    /// <param name="pageSize">Size of page.</param>
    /// <param name="service">Service handling pagination.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 204 if empty or 200 with data and paging links.</returns>
    internal static async Task<IResult> Page<TPageResults, TOutput>(
        int pageNumber,
        int pageSize,
        IPage<TPageResults> service,
        ILogger logger,
        CancellationToken cancellationToken = default)
        where TPageResults : Domain.Abstractions.Repositories.Interfaces.IPageResults<TOutput>
    {
        var result = await service.Page(pageNumber, pageSize, cancellationToken);

        if (result.IsT1)
        {
            return ProcessException(result.AsT1);
        }

        ResponseProcessorLogger.LogQueryResultSuccess(logger, typeof(TOutput).Name);

        return PageResult<TOutput>.Ok(result.AsT0);
    }

    /// <summary>
    /// Processes a delete operation and returns a 204 No Content result.
    /// </summary>
    /// <param name="id">The id of item to delete.</param>
    /// <param name="repository">Repository to call delete on.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP 204 No Content result.</returns>
    internal static async Task<IResult> Delete<TKey>(
        TKey id,
        Domain.Abstractions.Repositories.Interfaces.IDelete<TKey> repository,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        ResponseProcessorLogger.LogDeleteOperationStarting(logger);

        await repository.Delete(id, cancellationToken);

        ResponseProcessorLogger.LogDeleteOperationCompleted(logger);

        return Results.NoContent();
    }

    /// <summary>
    /// Processes an update operation with validation and returns an appropriate HTTP result.
    /// </summary>
    /// <typeparam name="TModel">The type of the model to validate and update.</typeparam>
    /// <param name="id">The id of the item to update.</param>
    /// <param name="model">Model to update with.</param>
    /// <param name="service">Update service to call.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 400 with validation errors or 204 No Content on success.</returns>
    internal static async Task<IResult> Update<TModel>(
        Guid id,
        TModel model,
        IUpdate<TModel> service,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        ResponseProcessorLogger.LogUpdateOperationStarting(
            logger,
            typeof(TModel).Name);

        var result = await service.Update(id, model, cancellationToken);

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
    /// <typeparam name="TModel">The type of the model to validate and create.</typeparam>
    /// <param name="model">The model to create.</param>
    /// <param name="service">The creation service to call.</param>
    /// <param name="routeName">The name of the route for the created resource.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="cancellationToken">Cancellation token for the async operation.</param>
    /// <returns>An HTTP result: 400 with validation errors or 201 Created with location header on success.</returns>
    internal static async Task<IResult> Create<TModel>(
        TModel model,
        ICreate<TModel> service,
        string routeName,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        ResponseProcessorLogger.LogCreateOperationStarting(logger, typeof(TModel).Name);

        var result = await service.Create(model, cancellationToken);

        if (result.IsT1)
        {
            return ProcessException(result.AsT1);
        }

        ResponseProcessorLogger.LogCreateOperationCompleted(logger, typeof(TModel).Name);

        return Results.CreatedAtRoute(routeName, new { id = result.AsT0 });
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