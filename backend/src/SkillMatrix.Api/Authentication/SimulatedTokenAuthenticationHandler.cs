using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Validates the presented bearer token against the configured simulated identity set and
/// issues a principal carrying the user identifier, mocked display name, mocked department, and
/// scopes. It is never minted from credentials — it only ever reads and validates the static
/// configuration.
///
/// The 401 and 403 outcomes are written here as the same response envelope every other
/// endpoint returns, because authentication and authorization failures happen before the
/// request ever reaches the mediator pipeline or the exception-handling middleware.
/// </summary>
public sealed class SimulatedTokenAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    /// <summary>Name this authentication scheme is registered under.</summary>
    public const string SchemeName = "SimulatedBearer";

    private const string BearerPrefix = "Bearer ";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    private readonly IOptionsMonitor<SimulatedIdentityOptions> identityOptions;

    /// <summary>Creates the handler over the scheme options and the simulated identity configuration.</summary>
    /// <param name="options">Options for this authentication scheme.</param>
    /// <param name="logger">Factory for the handler's diagnostic log.</param>
    /// <param name="encoder">URL encoder required by the base handler.</param>
    /// <param name="identityOptions">The configured simulated identity set.</param>
    public SimulatedTokenAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IOptionsMonitor<SimulatedIdentityOptions> identityOptions)
        : base(options, logger, encoder)
    {
        this.identityOptions = identityOptions;
    }

    /// <inheritdoc />
    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var configuration = identityOptions.CurrentValue;

        if (!configuration.Enabled)
        {
            return Task.FromResult(AuthenticateResult.Fail("Simulated identity is disabled."));
        }

        if (!Request.Headers.TryGetValue("Authorization", out var headerValues))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var headerValue = headerValues.ToString();

        if (!headerValue.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var presentedToken = headerValue[BearerPrefix.Length..].Trim();

        var matched = configuration.Tokens.FirstOrDefault(token =>
            string.Equals(token.Token, presentedToken, StringComparison.Ordinal));

        if (matched is null)
        {
            return Task.FromResult(AuthenticateResult.Fail("Unrecognized token."));
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, matched.UserId),
            new(SimulatedIdentityClaimTypes.DisplayName, matched.DisplayName),
            new(SimulatedIdentityClaimTypes.Department, matched.Department),
        };

        if (matched.EmployeeId is { } employeeId)
        {
            claims.Add(new Claim(SimulatedIdentityClaimTypes.EmployeeId, employeeId.ToString()));
        }

        claims.AddRange(matched.Scopes.Select(scope => new Claim(SimulatedIdentityClaimTypes.Scope, scope)));

        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    /// <inheritdoc />
    protected override Task HandleChallengeAsync(AuthenticationProperties properties) =>
        WriteEnvelopeAsync(StatusCodes.Status401Unauthorized, ResponseCode.Unauthenticated, "error.identity.unauthenticated");

    /// <inheritdoc />
    protected override Task HandleForbiddenAsync(AuthenticationProperties properties) =>
        WriteEnvelopeAsync(StatusCodes.Status403Forbidden, ResponseCode.Forbidden, "error.identity.forbidden");

    private async Task WriteEnvelopeAsync(int statusCode, ResponseCode responseCode, string message)
    {
        Response.StatusCode = statusCode;
        Response.ContentType = "application/json";

        var envelope = new Envelope<object?>(responseCode, message, null, null);

        await Response.WriteAsync(JsonSerializer.Serialize(envelope, SerializerOptions));
    }
}
