namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to create a skill category.</summary>
public sealed class CreateSkillCategoryRequest
{
    /// <summary>Short code, unique across all categories.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the category.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the category groups.</summary>
    public string? Description { get; init; }
}
