using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Removes a production line that no other record references.</summary>
/// <param name="Id">Identifier of the production line.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteProductionLineCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
