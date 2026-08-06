using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Restores a deactivated area to the active state.</summary>
/// <param name="Id">Identifier of the area.</param>
/// <param name="Reason">Why the area is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateAreaCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<AreaResult>, IReasonedCommand, ITenantScopedRequest;
