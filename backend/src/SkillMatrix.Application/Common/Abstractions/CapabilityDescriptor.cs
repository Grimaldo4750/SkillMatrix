namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>One published capability, in the shape the identity provider's catalog import reads.</summary>
/// <param name="Name">Stable name a token's scope claim carries.</param>
/// <param name="Description">What granting it allows, written for the administrator deciding.</param>
/// <param name="Group">Grouping the provider's permission matrix displays it under.</param>
public sealed record CapabilityDescriptor(string Name, string Description, string Group);
