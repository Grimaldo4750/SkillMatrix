using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Reads one training agent by identifier.</summary>
/// <param name="Id">Identifier of the agent.</param>
public sealed record GetTrainingAgentByIdQuery(Guid Id) : IQuery<TrainingAgentResult>, ITenantScopedRequest;
