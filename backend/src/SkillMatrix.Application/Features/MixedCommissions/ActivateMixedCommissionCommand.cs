using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Restores a deactivated mixed commission to the active state. Distinct from
/// <see cref="ActivateCommissionStatusCommand" />, which transitions the commission's own
/// lifecycle status from <c>Draft</c> to <c>Active</c>.
/// </summary>
/// <param name="Id">Identifier of the commission.</param>
/// <param name="Reason">Why the commission is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateMixedCommissionCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<MixedCommissionResult>, IReasonedCommand, ITenantScopedRequest;
