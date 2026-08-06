using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Deactivates a department. The row is never removed.</summary>
/// <param name="Id">Identifier of the department.</param>
/// <param name="Reason">Why the department is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateDepartmentCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<DepartmentResult>, IReasonedCommand, ITenantScopedRequest;
