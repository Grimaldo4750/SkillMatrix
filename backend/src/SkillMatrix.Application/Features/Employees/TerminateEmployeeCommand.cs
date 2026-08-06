using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>
/// Ends the employment relationship: records the termination date, closes the currently open
/// assignment, and deactivates the employee, all in one operation. Distinct from the generic
/// deactivate, which carries no termination date and leaves the open assignment untouched.
/// </summary>
/// <param name="Id">Identifier of the employee.</param>
/// <param name="TerminationDate">Date the employment relationship ended.</param>
/// <param name="Reason">Why the employee is being terminated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record TerminateEmployeeCommand(Guid Id, DateOnly TerminationDate, string Reason, byte[] RowVersion)
    : ICommand<EmployeeResult>, IReasonedCommand, ITenantScopedRequest;
