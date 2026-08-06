namespace SkillMatrix.Api.Authentication;

/// <summary>
/// One unit of permission the code enforces, described as the identity provider's permission
/// catalog expects it. The same definition both registers the authorization policy an endpoint
/// requires and is published for the provider to import, so the two can never drift apart.
/// </summary>
/// <param name="Name">Stable name carried in a token's scope claim.</param>
/// <param name="Description">What granting it allows, written for the administrator deciding.</param>
/// <param name="Group">Grouping the provider's permission matrix displays it under.</param>
public sealed record Capability(string Name, string Description, string Group);
