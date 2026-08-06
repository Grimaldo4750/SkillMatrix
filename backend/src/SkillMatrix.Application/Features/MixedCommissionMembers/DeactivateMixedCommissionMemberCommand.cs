using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Deactivates a mixed commission member. The row is never removed.</summary>
/// <param name="Id">Identifier of the membership.</param>
/// <param name="Reason">Why the membership is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateMixedCommissionMemberCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<MixedCommissionMemberResult>, IReasonedCommand, ITenantScopedRequest;
