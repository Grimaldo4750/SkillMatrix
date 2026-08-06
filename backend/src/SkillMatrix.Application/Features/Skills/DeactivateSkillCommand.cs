using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Deactivates a skill. The row is never removed.</summary>
/// <param name="Id">Identifier of the skill.</param>
/// <param name="Reason">Why the skill is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateSkillCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SkillResult>, IReasonedCommand, ITenantScopedRequest;
