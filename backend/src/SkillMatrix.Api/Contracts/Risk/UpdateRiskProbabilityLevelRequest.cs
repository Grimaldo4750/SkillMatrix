namespace SkillMatrix.Api.Contracts.Risk;

/// <summary>Body of a request to replace the wording and colour token of a probability level.</summary>
public sealed class UpdateRiskProbabilityLevelRequest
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
