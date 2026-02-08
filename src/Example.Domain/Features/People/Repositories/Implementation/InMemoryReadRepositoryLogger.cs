using Microsoft.Extensions.Logging;
using System.Diagnostics.CodeAnalysis;

namespace Example.Domain.Features.People.Repositories.Implementation;

/// <summary>
/// Provides structured logging for in-memory read repository operations.
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class InMemoryReadRepositoryLogger
{
    /// <summary>
    /// Logs when a query returns no records.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Query returned no records")]
    internal static partial void LogNoRecords(
        ILogger logger);

    /// <summary>
    /// Logs when a query returns records.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="count">The number of records returned.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Query returned {count} records")]
    internal static partial void LogRecords(
        ILogger logger,
        int count);

    /// <summary>
    /// Logs when a paged query returns records.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="count">The number of records returned.</param>
    /// <param name="pageNumber">The requested page number.</param>
    /// <param name="pageSize">The requested page size.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Query returned {count} records at page {pageNumber} and a request size of {pageSize}")]
    internal static partial void LogPagedRecords(
        ILogger logger,
        int count,
        int pageNumber,
        int pageSize);

    /// <summary>
    /// Logs when a record is found by Guid identifier.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier value.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Record found for {id}")]
    internal static partial void LogFound(
        ILogger logger,
        Guid id);

    /// <summary>
    /// Logs when a record is found by string identifier.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier value.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Record found for {id}")]
    internal static partial void LogFound(
        ILogger logger,
        string id);

    /// <summary>
    /// Logs when a record is not found by Guid identifier.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier value.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "No record found for {id}")]
    internal static partial void LogNotFound(
        ILogger logger,
        Guid id);

    /// <summary>
    /// Logs when a record is not found by string identifier.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier value.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "No record found for {id}")]
    internal static partial void LogNotFound(
        ILogger logger,
        string id);
}