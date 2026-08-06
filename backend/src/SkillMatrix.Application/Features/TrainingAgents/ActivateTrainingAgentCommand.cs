using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Restores a deactivated training agent to the active state.</summary>
/// <param name="Id">Identifier of the agent.</param>
/// <param name="Reason">Why the agent is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateTrainingAgentCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<TrainingAgentResult>, IReasonedCommand, ITenantScopedRequest;
