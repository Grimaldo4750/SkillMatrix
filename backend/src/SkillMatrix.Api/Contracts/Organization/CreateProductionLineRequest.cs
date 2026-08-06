namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to create a production line.</summary>
public sealed class CreateProductionLineRequest
{
    /// <summary>Identifier of the department the line belongs to.</summary>
    public required Guid DepartmentId { get; init; }

    /// <summary>Short code, unique within the department.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the line.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the line produces.</summary>
    public string? Description { get; init; }
}
