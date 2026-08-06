using Microsoft.Extensions.Options;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Enforces that the identity provider is fully described before the application accepts a
/// request. Registered with <c>ValidateOnStart()</c>, so a deployment pointed at nothing, or at
/// a malformed address, fails at boot rather than refusing every token afterwards with a
/// message that reads like a permissions problem.
/// </summary>
public sealed class GatekeeperOptionsValidator : IValidateOptions<GatekeeperOptions>
{
    private readonly IHostEnvironment environment;

    /// <summary>Creates the validator over the hosting environment it checks against.</summary>
    /// <param name="environment">The environment the application is running in.</param>
    public GatekeeperOptionsValidator(IHostEnvironment environment) => this.environment = environment;

    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, GatekeeperOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var failures = new List<string>();

        // Audience validation is disabled only while the provider is being confirmed to stamp the
        // audience on issued tokens. Left disabled outside development it becomes fail-open: any
        // token the issuer signed, for any application, would be accepted here.
        if (!options.ValidateAudience && !environment.IsDevelopment())
        {
            failures.Add(
                $"'{GatekeeperOptions.SectionName}:ValidateAudience' must be enabled outside development.");
        }

        if (string.IsNullOrWhiteSpace(options.Authority))
        {
            failures.Add($"'{GatekeeperOptions.SectionName}:Authority' is required.");
        }
        else if (!Uri.TryCreate(options.Authority, UriKind.Absolute, out _))
        {
            failures.Add($"'{GatekeeperOptions.SectionName}:Authority' must be an absolute URI.");
        }

        if (string.IsNullOrWhiteSpace(options.Audience))
        {
            failures.Add($"'{GatekeeperOptions.SectionName}:Audience' is required.");
        }

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }
}
