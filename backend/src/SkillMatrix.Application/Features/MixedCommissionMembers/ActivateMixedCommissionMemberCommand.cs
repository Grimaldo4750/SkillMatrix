using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Restores a deactivated mixed commission member to the active state.</summary>
/// <param name="Id">Identifier of the membership.</param>
/// <param name="Reason">Why the membership is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateMixedCommissionMemberCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<MixedCommissionMemberResult>, IReasonedCommand, ITenantScopedRequest;
