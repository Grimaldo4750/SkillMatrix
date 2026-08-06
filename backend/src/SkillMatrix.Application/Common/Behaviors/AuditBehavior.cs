using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Application.Common.Behaviors;

/// <summary>
/// Writes one audit entry for every change a command stages, inside the same transaction as the
/// change itself. Because it sits in the pipeline rather than in the handlers, no mutating path
/// can forget to audit, and because it runs before the unit of work commits, an audit failure
/// takes the whole operation down with it.
/// </summary>
/// <typeparam name="TMessage">The command being handled.</typeparam>
/// <typeparam name="TResponse">The response the handler produces.</typeparam>
public sealed class AuditBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly IAuditSnapshotSource snapshotSource;
    private readonly IAuditEntryRepository auditEntries;
    private readonly ICurrentUser currentUser;
    private readonly IClock clock;

    /// <summary>Creates the behavior over the staged changes, the trail, the caller, and the clock.</summary>
    /// <param name="snapshotSource">Reports the changes the handler staged.</param>
    /// <param name="auditEntries">Append-only access to the audit trail.</param>
    /// <param name="currentUser">The caller of the current operation.</param>
    /// <param name="clock">Source of the instant recorded on each entry.</param>
    public AuditBehavior(
        IAuditSnapshotSource snapshotSource,
        IAuditEntryRepository auditEntries,
        ICurrentUser currentUser,
        IClock clock)
    {
        this.snapshotSource = snapshotSource;
        this.auditEntries = auditEntries;
        this.currentUser = currentUser;
        this.clock = clock;
    }

    /// <summary>Handles the command, then appends one audit entry per staged change.</summary>
    /// <param name="message">The command being handled.</param>
    /// <param name="next">The rest of the pipeline.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response produced by the rest of the pipeline.</returns>
    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var response = await next(message, cancellationToken);

        // ICommand (bare) is an unrelated void-command marker in this library; ICommand<T>
        // implements IBaseCommand, which is the check that actually matches our commands.
        if (message is not IBaseCommand)
        {
            return response;
        }

        var reason = message is IReasonedCommand reasoned ? reasoned.Reason : null;
        var occurredOn = clock.UtcNow;

        foreach (var change in snapshotSource.CapturePendingChanges(occurredOn))
        {
            auditEntries.Append(new AuditEntry
            {
                EntityType = change.EntityType,
                EntityId = change.EntityId,
                Action = change.Action,
                ActingUserId = currentUser.UserId,
                ActingUserDisplayName = currentUser.DisplayName,
                OccurredOn = occurredOn,
                Reason = reason,
                BeforeState = change.BeforeState,
                AfterState = change.AfterState,
            });
        }

        return response;
    }
}
