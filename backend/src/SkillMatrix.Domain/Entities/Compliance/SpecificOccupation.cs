using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// An official labour-authority specific occupation named on the labour skill certificate. Its
/// code and Spanish wording follow the same immutability rule as the thematic area.
/// </summary>
public sealed class SpecificOccupation : Entity
{
    /// <summary>Official code published by the labour authority.</summary>
    public required string OfficialCode { get; set; }

    /// <summary>Official Spanish wording, stored verbatim and never translated.</summary>
    public required string OfficialName { get; set; }

    /// <summary>English label used for internal display only.</summary>
    public string? EnglishLabel { get; set; }
}
