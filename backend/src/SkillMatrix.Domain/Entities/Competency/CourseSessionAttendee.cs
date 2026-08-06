using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>The participation of one worker in one delivered session.</summary>
public sealed class CourseSessionAttendee : TenantEntity
{
    /// <summary>Identifier of the session attended.</summary>
    public required Guid CourseSessionId { get; set; }

    /// <summary>Identifier of the attending employee.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Indicates that the worker was present.</summary>
    public bool Attended { get; set; }

    /// <summary>Assessment score, where the course is scored.</summary>
    public decimal? Score { get; set; }

    /// <summary>Indicates whether the worker passed, once the outcome is known.</summary>
    public bool? Passed { get; set; }

    /// <summary>The session attended.</summary>
    public CourseSession? CourseSession { get; set; }

    /// <summary>The attending employee.</summary>
    public Employee? Employee { get; set; }
}
