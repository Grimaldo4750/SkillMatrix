using Microsoft.Extensions.Options;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Enforces the two startup rules the identity contract fixes for the simulated scaffold: it
/// must never be enabled in Production, and its tokens must be non-empty and unique. Registered
/// with <c>ValidateOnStart()</c>, so a misconfigured deployment fails at boot rather than on the
/// first request.
/// </summary>
public sealed class SimulatedIdentityOptionsValidator : IValidateOptions<SimulatedIdentityOptions>
{
    private readonly IHostEnvironment environment;

    /// <summary>Creates the validator over the hosting environment it checks against.</summary>
    /// <param name="environment">The environment the application is running in.</param>
    public SimulatedIdentityOptionsValidator(IHostEnvironment environment) => this.environment = environment;

    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, SimulatedIdentityOptions options)
    {
        if (!options.Enabled)
        {
            return ValidateOptionsResult.Success;
        }

        if (environment.IsProduction())
        {
            return ValidateOptionsResult.Fail(
                "The simulated identity scaffold must not be enabled in a Production environment.");
        }

        if (options.Tokens.Any(token => string.IsNullOrWhiteSpace(token.Token)))
        {
            return ValidateOptionsResult.Fail("Every simulated identity token must have a non-empty value.");
        }

        var duplicateTokens = options.Tokens
            .GroupBy(token => token.Token, StringComparer.Ordinal)
            .Any(group => group.Count() > 1);

        if (duplicateTokens)
        {
            return ValidateOptionsResult.Fail("Simulated identity token values must be unique.");
        }

        return ValidateOptionsResult.Success;
    }
}
