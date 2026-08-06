namespace SkillMatrix.Api.Contracts.Risk;

/// <summary>Body of a request to replace the wording and colour token of a impact level.</summary>
public sealed class UpdateRiskImpactLevelRequest
{
    /// <summary>Name shown for the level.</summary>
    public required string Name { get; init; }

    /// <summary>Explanation of when the level applies.</summary>
    public string? Description { get; init; }

    /// <summary>Design-system colour token used to render the level.</summary>
    public required string ColorToken { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
