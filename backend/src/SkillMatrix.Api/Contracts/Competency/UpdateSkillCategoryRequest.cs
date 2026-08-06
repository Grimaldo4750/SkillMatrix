namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to replace the writable fields of a skill category.</summary>
public sealed class UpdateSkillCategoryRequest
{
    /// <summary>Short code, unique across all categories.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the category.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the category groups.</summary>
    public string? Description { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
