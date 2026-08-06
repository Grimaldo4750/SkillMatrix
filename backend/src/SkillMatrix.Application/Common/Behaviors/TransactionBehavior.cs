using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Common.Behaviors;

/// <summary>
/// Commits the changes a command staged, as one transaction, once the rest of the pipeline has
/// run. Queries pass through untouched, so a read never opens a transaction.
/// </summary>
/// <typeparam name="TMessage">The message being handled.</typeparam>
/// <typeparam name="TResponse">The response the handler produces.</typeparam>
public sealed class TransactionBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly IUnitOfWork unitOfWork;

    /// <summary>Creates the behavior over the unit of work that commits staged changes.</summary>
    /// <param name="unitOfWork">Commits the changes staged during the operation.</param>
    public TransactionBehavior(IUnitOfWork unitOfWork) => this.unitOfWork = unitOfWork;

    /// <summary>Handles the message and commits, when the message is a command.</summary>
    /// <param name="message">The message being handled.</param>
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
        if (message is IBaseCommand)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return response;
    }
}
