using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Deactivates an area. The row is never removed.</summary>
/// <param name="Id">Identifier of the area.</param>
/// <param name="Reason">Why the area is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateAreaCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<AreaResult>, IReasonedCommand, ITenantScopedRequest;
