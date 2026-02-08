using System.Diagnostics.CodeAnalysis;

namespace Example.Api.Processors;

/// <summary>
/// Provides structured logging for response processor operations.
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class ResponseProcessorLogger
{
    /// <summary>
    /// Logs when a query result is not found.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The queried type name.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Query returned not found for type: {TypeName}")]
    internal static partial void LogQueryResultNotFound(
        ILogger logger,
        string typeName);

    /// <summary>
    /// Logs when a query result is empty.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The queried type name.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Query returned empty list for type: {TypeName}")]
    internal static partial void LogQueryResultEmpty(
        ILogger logger,
        string typeName);

    /// <summary>
    /// Logs when a query result is successful.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The queried type name.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Query returned success for type: {TypeName}")]
    internal static partial void LogQueryResultSuccess(
        ILogger logger,
        string typeName);

    /// <summary>
    /// Logs when a delete operation starts.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Delete operation starting")]
    internal static partial void LogDeleteOperationStarting(
        ILogger logger);

    /// <summary>
    /// Logs when a delete operation completes.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Delete operation completed")]
    internal static partial void LogDeleteOperationCompleted(
        ILogger logger);

    /// <summary>
    /// Logs when validation fails for a model.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The model type name.</param>
    /// <param name="errorCount">The number of validation errors.</param>
    [LoggerMessage(Level = LogLevel.Warning, Message = "Validation failed for type: {TypeName} with {ErrorCount} errors")]
    internal static partial void LogValidationFailed(
        ILogger logger,
        string typeName,
        int errorCount);

    /// <summary>
    /// Logs when an update operation starts.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The model type name.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Update operation starting for type: {TypeName}")]
    internal static partial void LogUpdateOperationStarting(
        ILogger logger,
        string typeName);

    /// <summary>
    /// Logs when an update operation completes.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The model type name.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Update operation completed for type: {TypeName}")]
    internal static partial void LogUpdateOperationCompleted(
        ILogger logger,
        string typeName);

    /// <summary>
    /// Logs when a create operation starts.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The model type name.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Create operation starting for type: {TypeName}")]
    internal static partial void LogCreateOperationStarting(
        ILogger logger,
        string typeName);

    /// <summary>
    /// Logs when a create operation completes.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="typeName">The model type name.</param>
    [LoggerMessage(Level = LogLevel.Information, Message = "Create operation completed for type: {TypeName}")]
    internal static partial void LogCreateOperationCompleted(
        ILogger logger,
        string typeName);
}