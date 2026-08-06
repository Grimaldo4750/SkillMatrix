using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Employees;

/// <summary>Restores a deactivated employee to the active state.</summary>
/// <param name="Id">Identifier of the employee.</param>
/// <param name="Reason">Why the employee is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateEmployeeCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<EmployeeResult>, IReasonedCommand, ITenantScopedRequest;
