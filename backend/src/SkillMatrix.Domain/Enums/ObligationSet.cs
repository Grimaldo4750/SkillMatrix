namespace SkillMatrix.Domain.Enums;

/// <summary>
/// The set of psychosocial-risk obligations that applies to a work centre, determined by its
/// active headcount. The mixed-commission obligation accompanies the full set.
/// </summary>
public enum ObligationSet
{
    /// <summary>Fifteen active employees or fewer: policy definition and dissemination only.</summary>
    Basic = 1,

    /// <summary>Sixteen to fifty active employees: adds identification, control measures, and records.</summary>
    Intermediate = 2,

    /// <summary>Above fifty active employees: adds environment evaluation and formal training.</summary>
    Full = 3,
}
