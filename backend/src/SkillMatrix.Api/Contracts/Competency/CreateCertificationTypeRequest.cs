namespace SkillMatrix.Api.Contracts.Competency;

/// <summary>Body of a request to create a certification type.</summary>
public sealed class CreateCertificationTypeRequest
{
    /// <summary>Short code, unique across all types.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the type.</summary>
    public required string Name { get; init; }

    /// <summary>The kind of body that issues certifications of this type.</summary>
    public required string IssuerCategory { get; init; }

    /// <summary>How long a certification of this type stays valid, in whole months, where it lapses.</summary>
    public int? ValidityMonths { get; init; }

    /// <summary>Whether a certification of this type is invalid without an evidence document.</summary>
    public required bool RequiresDocument { get; init; }
}
