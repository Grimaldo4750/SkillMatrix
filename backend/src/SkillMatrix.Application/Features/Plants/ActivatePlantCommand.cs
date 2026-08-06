using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Restores a deactivated work centre to the active state.</summary>
/// <param name="Id">Identifier of the plant.</param>
/// <param name="Reason">Why the plant is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivatePlantCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<PlantResult>, IReasonedCommand, ITenantScopedRequest;
