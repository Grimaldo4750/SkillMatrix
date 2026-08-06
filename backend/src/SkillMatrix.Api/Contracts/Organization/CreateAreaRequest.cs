namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to create an area.</summary>
public sealed class CreateAreaRequest
{
    /// <summary>Identifier of the plant the area belongs to.</summary>
    public required Guid PlantId { get; init; }

    /// <summary>Short code, unique within the plant.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the area.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the area covers.</summary>
    public string? Description { get; init; }
}
