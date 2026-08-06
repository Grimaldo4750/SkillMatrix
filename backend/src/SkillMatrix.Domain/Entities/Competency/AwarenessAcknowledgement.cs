using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.People;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>A dated acknowledgement that a worker was made aware of a topic.</summary>
public sealed class AwarenessAcknowledgement : TenantEntity
{
    /// <summary>Identifier of the topic acknowledged.</summary>
    public required Guid AwarenessTopicId { get; set; }

    /// <summary>Identifier of the acknowledging worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Date the acknowledgement was given.</summary>
    public required DateOnly AcknowledgedOn { get; set; }

    /// <summary>Identifier of the signed acknowledgement sheet, where one was captured.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>The topic acknowledged.</summary>
    public AwarenessTopic? AwarenessTopic { get; set; }

    /// <summary>The acknowledging worker.</summary>
    public Employee? Employee { get; set; }

    /// <summary>The signed acknowledgement sheet.</summary>
    public Document? Document { get; set; }
}
