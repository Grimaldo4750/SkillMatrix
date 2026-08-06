using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Transitions a mixed commission from <c>Draft</c> to <c>Active</c>. Named distinctly from the
/// record-level <see cref="ActivateMixedCommissionCommand" /> so the two are never confused —
/// this one enforces the representation-parity and officer rules and that no other
/// commission at the same plant is already active.
/// </summary>
/// <param name="Id">Identifier of the commission.</param>
/// <param name="Reason">Why the commission is being activated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateCommissionStatusCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<MixedCommissionResult>, IReasonedCommand, ITenantScopedRequest;
