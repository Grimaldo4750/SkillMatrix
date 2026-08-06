using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Removes a department that no other record references.</summary>
/// <param name="Id">Identifier of the department.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteDepartmentCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
