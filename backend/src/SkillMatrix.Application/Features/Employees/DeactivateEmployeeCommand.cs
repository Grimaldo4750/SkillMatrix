using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Deactivates an employee. The row is never removed.</summary>
/// <param name="Id">Identifier of the employee.</param>
/// <param name="Reason">Why the employee is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateEmployeeCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<EmployeeResult>, IReasonedCommand, ITenantScopedRequest;
