namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to replace the writable fields of a production line.</summary>
public sealed class UpdateProductionLineRequest
{
    /// <summary>Identifier of the department the line belongs to.</summary>
    public required Guid DepartmentId { get; init; }

    /// <summary>Short code, unique within the department.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the line.</summary>
    public required string Name { get; init; }

    /// <summary>Optional explanation of what the line produces.</summary>
    public string? Description { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
