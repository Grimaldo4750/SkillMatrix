namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to create a skill.</summary>
public sealed class CreateSkillRequest
{
    /// <summary>Identifier of the category the skill belongs to.</summary>
    public required Guid SkillCategoryId { get; init; }

    /// <summary>Short code, unique across all skills.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the skill.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the skill covers.</summary>
    public string? Description { get; init; }

    /// <summary>Whether a shortage of qualified people on this skill stops the line.</summary>
    public required bool IsCritical { get; init; }

    /// <summary>Whether the qualification lapses and has to be renewed.</summary>
    public required bool Expires { get; init; }

    /// <summary>How long the qualification stays valid, in whole months, when it expires.</summary>
    public int? ValidityMonths { get; init; }

    /// <summary>Whether achieving the skill requires a certification document.</summary>
    public required bool RequiresCertification { get; init; }

    /// <summary>Coverage requirements to create alongside a critical skill.</summary>
    public IReadOnlyList<CreateSkillCoverageRequirementRequestItem> CoverageRequirements { get; init; } = [];
}
