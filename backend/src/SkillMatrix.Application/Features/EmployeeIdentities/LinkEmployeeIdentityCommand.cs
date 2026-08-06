using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>Associates a worker with an account at the identity provider.</summary>
/// <param name="EmployeeId">Identifier of the worker.</param>
/// <param name="UserId">Identifier of the account at the identity provider.</param>
public sealed record LinkEmployeeIdentityCommand(Guid EmployeeId, Guid UserId)
    : ICommand<EmployeeIdentityResult>, ITenantScopedRequest;
