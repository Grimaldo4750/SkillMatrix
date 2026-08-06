namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>An official labour-authority specific occupation, as returned to a caller.</summary>
/// <param name="Id">Identifier of the specific occupation.</param>
/// <param name="OfficialCode">Official code published by the labour authority. Immutable.</param>
/// <param name="OfficialName">Official Spanish wording, verbatim. Immutable.</param>
/// <param name="EnglishLabel">English label used for internal display only.</param>
/// <param name="IsActive">Whether the specific occupation is currently active.</param>
/// <param name="CreatedOn">Instant the record was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record SpecificOccupationResult(
    Guid Id,
    string OfficialCode,
    string OfficialName,
    string? EnglishLabel,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
