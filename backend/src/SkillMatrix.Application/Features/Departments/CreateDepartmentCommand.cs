using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Creates a department of an area.</summary>
/// <param name="AreaId">Identifier of the area the department belongs to.</param>
/// <param name="Code">Short code, unique within the area.</param>
/// <param name="Name">Common name of the department.</param>
/// <param name="Description">Optional explanation of what the department covers.</param>
public sealed record CreateDepartmentCommand(Guid AreaId, string Code, string Name, string? Description)
    : ICommand<DepartmentResult>, ITenantScopedRequest;
