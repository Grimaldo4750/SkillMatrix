using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>A control measure adopted in response to an identified psychosocial risk.</summary>
public sealed class PsychosocialControlMeasure : TenantEntity
{
    /// <summary>Identifier of the campaign that prompted the measure.</summary>
    public required Guid PsychosocialCampaignId { get; set; }

    /// <summary>What the measure consists of.</summary>
    public required string Description { get; set; }

    /// <summary>Identifier of the employee accountable for carrying it out.</summary>
    public required Guid ResponsibleEmployeeId { get; set; }

    /// <summary>Date the measure is due.</summary>
    public required DateOnly DueDate { get; set; }

    /// <summary>Lifecycle state of the measure.</summary>
    public ControlMeasureStatus Status { get; set; } = ControlMeasureStatus.Planned;

    /// <summary>Identifier of the supporting evidence, where any was captured.</summary>
    public Guid? DocumentId { get; set; }

    /// <summary>The campaign that prompted the measure.</summary>
    public PsychosocialCampaign? PsychosocialCampaign { get; set; }

    /// <summary>The employee accountable for carrying it out.</summary>
    public Employee? ResponsibleEmployee { get; set; }

    /// <summary>The supporting evidence.</summary>
    public Document? Document { get; set; }
}
