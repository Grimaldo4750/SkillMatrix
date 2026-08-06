using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// The evaluation of the organizational environment, required of work centres above fifty
/// active employees.
/// </summary>
public sealed class OrganizationalEnvironmentEvaluation : TenantEntity
{
    /// <summary>Identifier of the campaign the evaluation belongs to.</summary>
    public required Guid PsychosocialCampaignId { get; set; }

    /// <summary>Which parts of the work centre the evaluation covered.</summary>
    public required string Scope { get; set; }

    /// <summary>Summary of what the evaluation found.</summary>
    public required string Result { get; set; }

    /// <summary>Date the evaluation was carried out.</summary>
    public required DateOnly EvaluatedOn { get; set; }

    /// <summary>The campaign the evaluation belongs to.</summary>
    public PsychosocialCampaign? PsychosocialCampaign { get; set; }
}
