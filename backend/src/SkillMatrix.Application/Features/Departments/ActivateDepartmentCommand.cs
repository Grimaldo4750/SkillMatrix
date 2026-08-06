using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Restores a deactivated department to the active state.</summary>
/// <param name="Id">Identifier of the department.</param>
/// <param name="Reason">Why the department is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateDepartmentCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<DepartmentResult>, IReasonedCommand, ITenantScopedRequest;
