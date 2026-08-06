using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Restores a deactivated production line to the active state.</summary>
/// <param name="Id">Identifier of the production line.</param>
/// <param name="Reason">Why the line is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateProductionLineCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<ProductionLineResult>, IReasonedCommand, ITenantScopedRequest;
