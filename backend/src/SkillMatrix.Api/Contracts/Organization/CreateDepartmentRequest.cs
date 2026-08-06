namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to create a department.</summary>
public sealed class CreateDepartmentRequest
{
    /// <summary>Identifier of the area the department belongs to.</summary>
    public required Guid AreaId { get; init; }

    /// <summary>Short code, unique within the area.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the department.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the department covers.</summary>
    public string? Description { get; init; }
}
