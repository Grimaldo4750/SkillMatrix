using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>A role definition owned by a department, holding one or more internal levels.</summary>
public sealed class JobPosition : TenantEntity
{
    /// <summary>Identifier of the department the job position belongs to.</summary>
    public required Guid DepartmentId { get; set; }

    /// <summary>Short code that identifies the job position, unique within its department.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the job position.</summary>
    public required string Name { get; set; }

    /// <summary>Optional explanation of the responsibilities the job position carries.</summary>
    public string? Description { get; set; }

    /// <summary>The department the job position belongs to.</summary>
    public Department? Department { get; set; }

    /// <summary>Internal levels of the job position, ordered by their ordinal.</summary>
    public ICollection<JobPositionLevel> Levels { get; } = [];
}
