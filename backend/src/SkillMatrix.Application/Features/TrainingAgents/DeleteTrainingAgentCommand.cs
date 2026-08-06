using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Removes a training agent that no other record references.</summary>
/// <param name="Id">Identifier of the agent.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteTrainingAgentCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
