using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Deactivates a training agent. The row is never removed.</summary>
/// <param name="Id">Identifier of the agent.</param>
/// <param name="Reason">Why the agent is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateTrainingAgentCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<TrainingAgentResult>, IReasonedCommand, ITenantScopedRequest;
