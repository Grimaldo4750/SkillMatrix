using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Restores a deactivated awareness topic to the active state.</summary>
/// <param name="Id">Identifier of the topic.</param>
/// <param name="Reason">Why the topic is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateAwarenessTopicCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<AwarenessTopicResult>, IReasonedCommand, ITenantScopedRequest;
