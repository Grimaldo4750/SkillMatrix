using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Creates a production line of a department.</summary>
/// <param name="DepartmentId">Identifier of the department the line belongs to.</param>
/// <param name="Code">Short code, unique within the department.</param>
/// <param name="Name">Common name of the line.</param>
/// <param name="Description">Optional explanation of what the line produces.</param>
public sealed record CreateProductionLineCommand(Guid DepartmentId, string Code, string Name, string? Description)
    : ICommand<ProductionLineResult>, ITenantScopedRequest;
