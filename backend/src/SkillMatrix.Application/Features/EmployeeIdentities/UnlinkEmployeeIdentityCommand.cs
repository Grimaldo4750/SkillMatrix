using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>
/// Removes the association between a worker and an account. The worker's record is untouched:
/// it is a regulated record kept for its statutory retention, while the association is
/// administrative bookkeeping that ends when the person leaves.
/// </summary>
/// <param name="EmployeeId">Identifier of the worker.</param>
public sealed record UnlinkEmployeeIdentityCommand(Guid EmployeeId) : ICommand, ITenantScopedRequest;
