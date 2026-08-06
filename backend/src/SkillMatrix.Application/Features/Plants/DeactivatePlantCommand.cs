using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Deactivates a work centre. The row is never removed.</summary>
/// <param name="Id">Identifier of the plant.</param>
/// <param name="Reason">Why the plant is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivatePlantCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<PlantResult>, IReasonedCommand, ITenantScopedRequest;
