using System;
using System.Linq;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// Stands in for the identity provider so the suite can exercise the API without a network
/// dependency on it. It mints exactly the claims a real access token carries, under the same
/// names, so that everything downstream — capability policies, tenant resolution, the caller
/// abstraction, the audit trail — runs unchanged.
///
/// The scope claim is emitted as one space-delimited value rather than one claim per capability.
/// That is the property most worth preserving here: an authorization check that compares against
/// a whole claim value passes a suite that splits them and refuses every real token.
/// </summary>
public sealed class TestTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    /// <summary>Name this authentication scheme is registered under.</summary>
    public const string SchemeName = "TestBearer";

    private const string BearerPrefix = "Bearer ";

    /// <summary>Creates the handler over the scheme options.</summary>
    /// <param name="options">Options for this authentication scheme.</param>
    /// <param name="logger">Factory for the handler's diagnostic log.</param>
    /// <param name="encoder">URL encoder required by the base handler.</param>
    public TestTokenAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    /// <inheritdoc />
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue("Authorization", out var headerValues))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var headerValue = headerValues.ToString();

        if (!headerValue.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var presented = headerValue[BearerPrefix.Length..].Trim();
        var principal = TestPrincipals.All.FirstOrDefault(candidate =>
            string.Equals(candidate.Token, presented, StringComparison.Ordinal));

        if (principal is null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Unrecognized token."));
        }

        // The scope claim carries only the five standard OIDC values, exactly as a real token
        // does, and capabilities arrive as one repeated claim each. A check written against the
        // wrong claim passes a suite that emits both and refuses every real token.
        List<Claim> claims =
        [
            new("sub", principal.UserId),
            new("name", principal.DisplayName),
            new("email", principal.Email),
            new("scope", "openid email profile roles offline_access"),
            .. principal.Capabilities.Select(capability => new Claim("permission", capability)),
        ];

        if (principal.TenantId is { } tenantId)
        {
            claims.Add(new Claim("tenant_id", tenantId.ToString()));
        }

        if (principal.IsGlobalAdministrator)
        {
            claims.Add(new Claim("super_admin", "true"));
        }

        var identity = new ClaimsIdentity(claims, SchemeName, "name", "role");
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
