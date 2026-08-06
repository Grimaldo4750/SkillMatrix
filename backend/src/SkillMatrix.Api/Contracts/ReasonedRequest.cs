namespace SkillMatrix.Api.Contracts;

/// <summary>
/// The body of every deactivate and activate request, across every catalog resource. Identical
/// shape everywhere on purpose: the reason is free text and therefore never travels in a URL.
/// </summary>
public sealed class ReasonedRequest
{
    /// <summary>Why the caller is issuing this operation.</summary>
    public required string Reason { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
