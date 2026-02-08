using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;

namespace Example.Domain.Features.People.Repositories.Implementation;

/// <summary>
/// Provides structured logging for in-memory write repository operations.
/// </summary>
[ExcludeFromCodeCoverage]
internal static partial class InMemoryWriteRepositoryLogger
{
    /// <summary>
    /// Logs when a record is created successfully.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The created identifier.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Successfully created record for id {id}")]
    internal static partial void LogCreationSuccess(
        ILogger logger,
        Guid id);

    /// <summary>
    /// Logs when record creation fails.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Successfully created record")]
    internal static partial void LogCreationFailure(
        ILogger logger);

    /// <summary>
    /// Logs an attempt to update a missing record.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier used.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Attempt to update a user with id of {id}")]
    internal static partial void LogAttemptToUpdateNonExistentPerson(
        ILogger logger,
        Guid id);

    /// <summary>
    /// Logs an update of an existing record.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier updated.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Update a user with id of {id}")]
    internal static partial void LogUpdatePerson(
        ILogger logger,
        Guid id);

    /// <summary>
    /// Logs an attempt to delete a missing record.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier used.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Attempt to update a user with id of {id}")]
    internal static partial void LogAttemptToDeleteNonExistentPerson(
        ILogger logger,
        Guid id);

    /// <summary>
    /// Logs deletion of an existing record.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    /// <param name="id">The identifier deleted.</param>
    [LoggerMessage(Level = LogLevel.Debug, Message = "Update a user with id of {id}")]
    internal static partial void LogDeletePerson(
        ILogger logger,
        Guid id);
}