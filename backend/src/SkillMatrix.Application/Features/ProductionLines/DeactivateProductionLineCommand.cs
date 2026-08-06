using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Deactivates a production line. The row is never removed.</summary>
/// <param name="Id">Identifier of the production line.</param>
/// <param name="Reason">Why the line is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateProductionLineCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<ProductionLineResult>, IReasonedCommand, ITenantScopedRequest;
