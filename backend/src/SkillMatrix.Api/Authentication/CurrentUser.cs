using System.Security.Claims;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Reads the authenticated caller from the current request's claims principal. This is the only
/// place the application learns who is acting, and it never falls back to a default identity: an
/// unauthenticated request simply reports empty values and <see cref="IsAuthenticated" /> as
/// <see langword="false" />.
/// </summary>
public sealed class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor httpContextAccessor;

    /// <summary>Creates the reader over the ambient HTTP context.</summary>
    /// <param name="httpContextAccessor">Accessor for the current request's context.</param>
    public CurrentUser(IHttpContextAccessor httpContextAccessor) => this.httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    /// <inheritdoc />
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    /// <inheritdoc />
    public string UserId => Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

    /// <inheritdoc />
    public string DisplayName => Principal?.FindFirst(SimulatedIdentityClaimTypes.DisplayName)?.Value ?? string.Empty;

    /// <inheritdoc />
    public string Department => Principal?.FindFirst(SimulatedIdentityClaimTypes.Department)?.Value ?? string.Empty;

    /// <inheritdoc />
    public Guid? EmployeeId =>
        Principal?.FindFirst(SimulatedIdentityClaimTypes.EmployeeId)?.Value is { } value
        && Guid.TryParse(value, out var employeeId)
            ? employeeId
            : null;

    /// <inheritdoc />
    public IReadOnlyCollection<string> Scopes =>
        Principal?.FindAll(SimulatedIdentityClaimTypes.Scope).Select(claim => claim.Value).ToArray() ?? [];
}
