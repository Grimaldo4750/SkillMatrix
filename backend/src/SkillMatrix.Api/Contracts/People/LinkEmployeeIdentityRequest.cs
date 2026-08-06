namespace SkillMatrix.Api.Contracts.People;

/// <summary>Body of a request associating a worker with an account at the identity provider.</summary>
/// <param name="UserId">Identifier of the account at the identity provider.</param>
public sealed record LinkEmployeeIdentityRequest(Guid UserId);
