namespace SkillMatrix.Api.Contracts.Compliance;

/// <summary>
/// Body of a request to update a specific occupation. <see cref="OfficialCode" /> and
/// <see cref="OfficialName" /> are accepted only so an attempt to write them is detected and
/// refused with <c>Forbidden</c>; only <see cref="EnglishLabel" /> is ever written.
/// </summary>
public sealed class UpdateSpecificOccupationRequest
{
    /// <summary>English label used for internal display only.</summary>
    public string? EnglishLabel { get; init; }

    /// <summary>Present only to detect and refuse an attempt to change the official code.</summary>
    public string? OfficialCode { get; init; }

    /// <summary>Present only to detect and refuse an attempt to change the official wording.</summary>
    public string? OfficialName { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
