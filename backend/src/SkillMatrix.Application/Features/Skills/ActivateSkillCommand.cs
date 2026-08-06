using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Restores a deactivated skill to the active state.</summary>
/// <param name="Id">Identifier of the skill.</param>
/// <param name="Reason">Why the skill is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateSkillCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<SkillResult>, IReasonedCommand, ITenantScopedRequest;
