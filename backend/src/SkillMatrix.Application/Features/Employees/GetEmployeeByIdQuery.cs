using Mediator;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Reads one employee by identifier.</summary>
/// <param name="Id">Identifier of the employee.</param>
public sealed record GetEmployeeByIdQuery(Guid Id) : IQuery<EmployeeResult>;
