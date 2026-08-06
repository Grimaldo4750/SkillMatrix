namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>An association between a worker and an account at the identity provider.</summary>
/// <param name="EmployeeId">Identifier of the worker.</param>
/// <param name="UserId">Identifier of the account at the identity provider.</param>
/// <param name="RowVersion">Concurrency token of the association.</param>
public sealed record EmployeeIdentityResult(Guid EmployeeId, Guid UserId, byte[] RowVersion);
