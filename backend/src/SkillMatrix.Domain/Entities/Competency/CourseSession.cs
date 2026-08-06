using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// A delivered instance of a course. Only a completed session may produce labour skill
/// certificates, because the certificate attests to a course that actually took place.
/// </summary>
public sealed class CourseSession : TenantEntity
{
    /// <summary>Identifier of the delivered course.</summary>
    public required Guid CourseId { get; set; }

    /// <summary>Identifier of the agent that delivered the session.</summary>
    public required Guid TrainingAgentId { get; set; }

    /// <summary>Identifier of the instructor, where the instructor is an employee.</summary>
    public Guid? InstructorEmployeeId { get; set; }

    /// <summary>First day of delivery.</summary>
    public required DateOnly StartDate { get; set; }

    /// <summary>Last day of delivery.</summary>
    public required DateOnly EndDate { get; set; }

    /// <summary>Where the session was delivered.</summary>
    public string? Location { get; set; }

    /// <summary>Lifecycle state of the session.</summary>
    public CourseSessionStatus Status { get; set; } = CourseSessionStatus.Planned;

    /// <summary>The delivered course.</summary>
    public Course? Course { get; set; }

    /// <summary>The agent that delivered the session.</summary>
    public TrainingAgent? TrainingAgent { get; set; }

    /// <summary>The instructor, where the instructor is an employee.</summary>
    public Employee? InstructorEmployee { get; set; }

    /// <summary>Participation records for the session.</summary>
    public ICollection<CourseSessionAttendee> Attendees { get; } = [];
}
