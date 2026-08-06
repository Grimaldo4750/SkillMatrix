using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Reads one production line by identifier.</summary>
/// <param name="Id">Identifier of the production line.</param>
public sealed record GetProductionLineByIdQuery(Guid Id) : IQuery<ProductionLineResult>, ITenantScopedRequest;
