using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Deactivates an awareness topic. The row is never removed.</summary>
/// <param name="Id">Identifier of the topic.</param>
/// <param name="Reason">Why the topic is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateAwarenessTopicCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<AwarenessTopicResult>, IReasonedCommand, ITenantScopedRequest;
