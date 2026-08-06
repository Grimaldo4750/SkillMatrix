using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Deactivates a mixed commission. The row is never removed.</summary>
/// <param name="Id">Identifier of the commission.</param>
/// <param name="Reason">Why the commission is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateMixedCommissionCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<MixedCommissionResult>, IReasonedCommand, ITenantScopedRequest;
