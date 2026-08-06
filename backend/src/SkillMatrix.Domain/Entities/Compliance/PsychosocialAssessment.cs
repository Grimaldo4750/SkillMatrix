using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// One individual result within a psychosocial campaign. Confidential: readable only by the
/// scopes granted for psychosocial data and excluded from ordinary employee reads.
/// </summary>
public sealed class PsychosocialAssessment : TenantEntity
{
    /// <summary>Identifier of the campaign the result belongs to.</summary>
    public required Guid PsychosocialCampaignId { get; set; }

    /// <summary>Identifier of the assessed worker.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Graded outcome of the assessment.</summary>
    public required PsychosocialRiskLevel RiskLevel { get; set; }

    /// <summary>Date the result was recorded.</summary>
    public required DateOnly RecordedOn { get; set; }

    /// <summary>The campaign the result belongs to.</summary>
    public PsychosocialCampaign? PsychosocialCampaign { get; set; }

    /// <summary>The assessed worker.</summary>
    public Employee? Employee { get; set; }
}
