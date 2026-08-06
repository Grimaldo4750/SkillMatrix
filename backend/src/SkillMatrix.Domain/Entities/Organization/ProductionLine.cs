using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>
/// A line or cell where work is performed. It is the unit at which critical-skill coverage is
/// measured, so a coverage requirement always names a line and a shift.
/// </summary>
public sealed class ProductionLine : TenantEntity
{
    /// <summary>Identifier of the department the line belongs to.</summary>
    public required Guid DepartmentId { get; set; }

    /// <summary>Short code that identifies the line, unique within its department.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the line.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of what the line produces.</summary>
    public string? Description { get; set; }

    /// <summary>The department the line belongs to.</summary>
    public Department? Department { get; set; }
}
