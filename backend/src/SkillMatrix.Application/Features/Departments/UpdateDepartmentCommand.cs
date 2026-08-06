using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Replaces the writable fields of a department.</summary>
/// <param name="Id">Identifier of the department.</param>
/// <param name="AreaId">Identifier of the area the department belongs to.</param>
/// <param name="Code">Short code, unique within the area.</param>
/// <param name="Name">Common name of the department.</param>
/// <param name="Description">Optional explanation of what the department covers.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateDepartmentCommand(
    Guid Id,
    Guid AreaId,
    string Code,
    string Name,
    string? Description,
    byte[] RowVersion) : ICommand<DepartmentResult>, ITenantScopedRequest;
