using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Reads the placement history of an employee, most recent first.</summary>
/// <param name="EmployeeId">Identifier of the employee.</param>
public sealed record GetEmployeeAssignmentsQuery(Guid EmployeeId) : IQuery<IReadOnlyList<EmployeeAssignmentResult>>, ITenantScopedRequest;
