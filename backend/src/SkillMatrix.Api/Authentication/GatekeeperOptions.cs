namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Settings describing the identity provider this API trusts. The API is a resource server
/// only: it holds no signing key and no credential of its own, discovering the keys it
/// validates against from the issuer's published configuration at runtime.
/// </summary>
public sealed class GatekeeperOptions
{
    /// <summary>Name of the configuration section these settings are bound from.</summary>
    public const string SectionName = "Gatekeeper";

    /// <summary>
    /// Base address of the identity provider, used both to discover its published
    /// configuration and to check the issuer of every presented token. It must match the
    /// issuer the tokens actually carry, trailing separator included.
    /// </summary>
    public string Authority { get; set; } = string.Empty;

    /// <summary>
    /// Audience this API is known by at the identity provider. Tokens naming a different
    /// audience are refused once <see cref="ValidateAudience" /> is enabled.
    /// </summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether the audience of a presented token is checked. It stays disabled until
    /// the identity provider is confirmed to stamp the audience on issued tokens, because
    /// enabling the check first refuses every token, interactive sign-ins included.
    /// </summary>
    public bool ValidateAudience { get; set; }

    /// <summary>
    /// Indicates whether discovery of the issuer's published configuration requires a secure
    /// transport. It is disabled only against a local provider served over plain HTTP.
    /// </summary>
    public bool RequireHttpsMetadata { get; set; } = true;
}
