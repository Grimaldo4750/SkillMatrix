using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.AwarenessTopics;

/// <summary>Removes an awareness topic that no other record references.</summary>
/// <param name="Id">Identifier of the topic.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteAwarenessTopicCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
