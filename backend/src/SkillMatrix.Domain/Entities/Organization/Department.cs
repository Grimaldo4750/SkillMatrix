using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>An organizational unit within an area, owning production lines and job positions.</summary>
public sealed class Department : TenantEntity
{
    /// <summary>Identifier of the area the department belongs to.</summary>
    public required Guid AreaId { get; set; }

    /// <summary>Short code that identifies the department, unique within its area.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the department.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of what the department covers.</summary>
    public string? Description { get; set; }

    /// <summary>The area the department belongs to.</summary>
    public Area? Area { get; set; }

    /// <summary>Production lines belonging to the department.</summary>
    public ICollection<ProductionLine> ProductionLines { get; } = [];

    /// <summary>Job positions defined within the department.</summary>
    public ICollection<JobPosition> JobPositions { get; } = [];
}
