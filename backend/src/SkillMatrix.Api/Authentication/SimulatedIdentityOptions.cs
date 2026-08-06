namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Binds the <c>SimulatedIdentity</c> configuration section: the temporary, maintainer-approved
/// scaffold that stands in for the identity provider. Principle X permits it under an explicit
/// sunset condition — it is removed in full by the identity-provider specification.
/// </summary>
public sealed class SimulatedIdentityOptions
{
    /// <summary>Name of the configuration section this type binds to.</summary>
    public const string SectionName = "SimulatedIdentity";

    /// <summary>
    /// Whether the scaffold is active. When <see langword="false" />, no token is accepted and
    /// every protected endpoint resolves to <c>Unauthenticated</c>.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>The configured bearer tokens, each resolving to one simulated caller.</summary>
    public IReadOnlyList<SimulatedIdentityToken> Tokens { get; set; } = [];
}
