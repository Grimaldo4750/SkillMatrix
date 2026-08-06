using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Reads one department by identifier.</summary>
/// <param name="Id">Identifier of the department.</param>
public sealed record GetDepartmentByIdQuery(Guid Id) : IQuery<DepartmentResult>, ITenantScopedRequest;
