using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Replaces the writable fields of a production line.</summary>
/// <param name="Id">Identifier of the production line.</param>
/// <param name="DepartmentId">Identifier of the department the line belongs to.</param>
/// <param name="Code">Short code, unique within the department.</param>
/// <param name="Name">Common name of the line.</param>
/// <param name="Description">Optional explanation of what the line produces.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateProductionLineCommand(
    Guid Id,
    Guid DepartmentId,
    string Code,
    string Name,
    string? Description,
    byte[] RowVersion) : ICommand<ProductionLineResult>, ITenantScopedRequest;
