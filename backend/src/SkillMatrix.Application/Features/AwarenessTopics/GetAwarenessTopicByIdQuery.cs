using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Reads one awareness topic by identifier.</summary>
/// <param name="Id">Identifier of the topic.</param>
public sealed record GetAwarenessTopicByIdQuery(Guid Id) : IQuery<AwarenessTopicResult>, ITenantScopedRequest;
