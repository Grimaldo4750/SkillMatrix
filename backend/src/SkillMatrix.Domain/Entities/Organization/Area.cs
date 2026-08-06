using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>A major division of a plant, grouping departments.</summary>
public sealed class Area : TenantEntity
{
    /// <summary>Identifier of the plant the area belongs to.</summary>
    public required Guid PlantId { get; set; }

    /// <summary>Short code that identifies the area, unique within its plant.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the area.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of what the area covers.</summary>
    public string? Description { get; set; }

    /// <summary>The plant the area belongs to.</summary>
    public Plant? Plant { get; set; }

    /// <summary>Departments belonging to the area.</summary>
    public ICollection<Department> Departments { get; } = [];
}
