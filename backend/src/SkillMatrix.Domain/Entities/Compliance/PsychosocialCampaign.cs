using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// An exercise identifying and analysing psychosocial risk factors at a work centre, run under
/// one of the official reference guides.
/// </summary>
public sealed class PsychosocialCampaign : TenantEntity
{
    /// <summary>Identifier of the work centre surveyed.</summary>
    public required Guid PlantId { get; set; }

    /// <summary>Official reference guide applied.</summary>
    public required PsychosocialInstrument Instrument { get; set; }

    /// <summary>First day of the campaign.</summary>
    public required DateOnly PeriodStart { get; set; }

    /// <summary>Last day of the campaign.</summary>
    public required DateOnly PeriodEnd { get; set; }

    /// <summary>Lifecycle state of the campaign.</summary>
    public ControlMeasureStatus Status { get; set; } = ControlMeasureStatus.Planned;

    /// <summary>Which parts of the work centre the campaign reached.</summary>
    public string? Scope { get; set; }

    /// <summary>The work centre surveyed.</summary>
    public Plant? Plant { get; set; }
}
