using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// An official labour-authority thematic area named on the labour skill certificate. Its code
/// and Spanish wording are fixed by the official instrument and are never edited, because
/// altering them invalidates the legal document. The English label exists only for internal
/// display.
/// </summary>
public sealed class ThematicArea : Entity
{
    /// <summary>Official code published by the labour authority.</summary>
    public required string OfficialCode { get; set; }

    /// <summary>Official Spanish wording, stored verbatim and never translated.</summary>
    public required string OfficialName { get; set; }

    /// <summary>English label used for internal display only.</summary>
    public string? EnglishLabel { get; set; }
}
