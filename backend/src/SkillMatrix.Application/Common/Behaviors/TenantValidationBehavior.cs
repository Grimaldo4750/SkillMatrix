using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;

namespace SkillMatrix.Application.Common.Behaviors;

/// <summary>
/// Refuses a request that cannot be carried out without an organization when none was resolved.
/// It sits in the pipeline rather than in the handlers so that no path can forget the check, and
/// it runs ahead of validation because there is nothing worth validating about a request that
/// will not be served.
///
/// Exactly one caller may proceed without an organization, and only to read: a global
/// administrator who nominated none, for whom reading across organizations is the point. Every
/// other unresolved request is refused, because a read would silently span organizations the
/// caller was never granted and a write would create a row belonging to none — invisible to
/// every later reader rather than visibly wrong.
/// </summary>
/// <typeparam name="TMessage">The message being handled.</typeparam>
/// <typeparam name="TResponse">The response the handler produces.</typeparam>
public sealed class TenantValidationBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly ITenantContext tenantContext;
    private readonly ICurrentUser currentUser;

    /// <summary>Creates the behavior over the resolved organization and the caller.</summary>
    /// <param name="tenantContext">The organization the current request runs within.</param>
    /// <param name="currentUser">The caller of the current request.</param>
    public TenantValidationBehavior(ITenantContext tenantContext, ICurrentUser currentUser)
    {
        this.tenantContext = tenantContext;
        this.currentUser = currentUser;
    }

    /// <summary>Refuses an unpartitioned request, or passes it on.</summary>
    /// <param name="message">The message being handled.</param>
    /// <param name="next">The rest of the pipeline.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The response produced by the rest of the pipeline.</returns>
    /// <exception cref="ForbiddenException">No organization was resolved for the request.</exception>
    public ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        if (message is ITenantScopedRequest && !tenantContext.IsResolved && !MayProceedUnresolved(message))
        {
            throw new ForbiddenException("error.tenant.unresolved");
        }

        return next(message, cancellationToken);
    }

    // ICommand (bare) is an unrelated void-command marker in this library; ICommand<T> implements
    // IBaseCommand, which is the check that actually matches our commands.
    private bool MayProceedUnresolved(TMessage message) =>
        currentUser.IsGlobalAdministrator && message is not IBaseCommand;
}
