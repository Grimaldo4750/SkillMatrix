namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to replace the writable fields of an area.</summary>
public sealed class UpdateAreaRequest
{
    /// <summary>Identifier of the plant the area belongs to.</summary>
    public required Guid PlantId { get; init; }

    /// <summary>Short code, unique within the plant.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the area.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the area covers.</summary>
    public string? Description { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
