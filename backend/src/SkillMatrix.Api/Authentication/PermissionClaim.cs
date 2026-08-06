using System.Security.Claims;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Reads the capabilities a caller was granted out of their token.
///
/// Capabilities travel as repeated <c>permission</c> claims, one per capability, expanded by the
/// identity provider from the roles the caller holds. The <c>scope</c> claim is deliberately not
/// consulted: scopes describe what a client application was allowed to ask for, and every
/// interactive client here asks for the same five standard values, so reading them would
/// authorize every signed-in user identically.
/// </summary>
public static class PermissionClaim
{
    /// <summary>Claim type the identity provider carries each granted capability in.</summary>
    public const string ClaimType = "permission";

    /// <summary>Claim type marking a caller who may act across organizations.</summary>
    public const string GlobalAdministratorClaimType = "super_admin";

    /// <summary>Returns every capability the principal's claims grant.</summary>
    /// <param name="principal">The caller to read, which may be null or unauthenticated.</param>
    /// <returns>The granted capability names, empty when none were presented.</returns>
    public static IReadOnlyCollection<string> Read(ClaimsPrincipal? principal) =>
        principal is null
            ? []
            : principal.FindAll(ClaimType)
                .Select(claim => claim.Value)
                .Distinct(StringComparer.Ordinal)
                .ToArray();

    /// <summary>Indicates whether the principal's claims grant the named capability.</summary>
    /// <param name="principal">The caller to read, which may be null or unauthenticated.</param>
    /// <param name="capability">The capability to look for.</param>
    /// <returns><see langword="true" /> when the capability was granted.</returns>
    public static bool Grants(ClaimsPrincipal? principal, string capability) =>
        principal is not null
        && principal.FindAll(ClaimType).Any(claim => string.Equals(claim.Value, capability, StringComparison.Ordinal));

    /// <summary>
    /// Indicates whether the caller may act across organizations. Such a caller normally carries
    /// no capability at all, so this is checked before any capability requirement rather than
    /// alongside it.
    /// </summary>
    /// <param name="principal">The caller to read, which may be null or unauthenticated.</param>
    /// <returns><see langword="true" /> when the caller is a global administrator.</returns>
    public static bool IsGlobalAdministrator(ClaimsPrincipal? principal) => string.Equals(
        principal?.FindFirst(GlobalAdministratorClaimType)?.Value,
        "true",
        StringComparison.OrdinalIgnoreCase);
}
