using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Shifts;

/// <summary>Restores a deactivated shift to the active state.</summary>
/// <param name="Id">Identifier of the shift.</param>
/// <param name="Reason">Why the shift is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateShiftCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<ShiftResult>, IReasonedCommand, ITenantScopedRequest;
