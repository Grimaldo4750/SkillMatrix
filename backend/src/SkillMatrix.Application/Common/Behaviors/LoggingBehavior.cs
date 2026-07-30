using Mediator;
using Microsoft.Extensions.Logging;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Common.Behaviors;

/// <summary>
/// Records the outcome of every operation in the structured log. It logs the operation, the
/// acting caller, and the result, and deliberately logs no personal data beyond the identifiers
/// needed to trace what happened.
/// </summary>
/// <typeparam name="TMessage">The message being handled.</typeparam>
/// <typeparam name="TResponse">The response the handler produces.</typeparam>
public sealed class LoggingBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly ILogger<LoggingBehavior<TMessage, TResponse>> logger;
    private readonly ICurrentUser currentUser;

    /// <summary>Creates the behavior over the log and the calling identity.</summary>
    /// <param name="logger">Destination for the structured records.</param>
    /// <param name="currentUser">The caller of the current operation.</param>
    public LoggingBehavior(
        ILogger<LoggingBehavior<TMessage, TResponse>> logger,
        ICurrentUser currentUser)
    {
        this.logger = logger;
        this.currentUser = currentUser;
    }

    /// <summary>Passes the message on and records how it ended.</summary>
    /// <param name="message">The message being handled.</param>
    /// <param name="next">The rest of the pipeline.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response produced by the rest of the pipeline.</returns>
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var operation = typeof(TMessage).Name;

        try
        {
            var response = await next(message, cancellationToken);

            logger.LogInformation(
                "Operation {Operation} completed for user {UserId}",
                operation,
                currentUser.UserId);

            return response;
        }
        catch (Exception exception)
        {
            logger.LogWarning(
                exception,
                "Operation {Operation} refused for user {UserId} with {Outcome}",
                operation,
                currentUser.UserId,
                exception.GetType().Name);

            throw;
        }
    }
}
