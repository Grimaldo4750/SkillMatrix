using System.Security.Claims;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Api.Authentication;

/// <summary>
/// Reads the authenticated caller from the current request's token. This is the only place the
/// application learns who is acting, and it never falls back to a default identity: an
/// unauthenticated request reports empty values and <see cref="IsAuthenticated" /> as
/// <see langword="false" />.
///
/// Claim names are read exactly as the identity provider emits them, which is why inbound claim
/// mapping is disabled where the scheme is configured. With mapping left on, the framework
/// rewrites the subject claim to a federation URI and nothing here would resolve.
/// </summary>
public sealed class CurrentUser : ICurrentUser
{
    private const string SubjectClaim = "sub";
    private const string NameClaim = "name";
    private const string EmailClaim = "email";
    

    private readonly IHttpContextAccessor httpContextAccessor;
    private readonly ITenantContext tenantContext;

    /// <summary>Creates the reader over the ambient request and the resolved organization.</summary>
    /// <param name="httpContextAccessor">Accessor for the current request's context.</param>
    /// <param name="tenantContext">The organization the current request runs within.</param>
    public CurrentUser(IHttpContextAccessor httpContextAccessor, ITenantContext tenantContext)
    {
        this.httpContextAccessor = httpContextAccessor;
        this.tenantContext = tenantContext;
    }

    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    /// <inheritdoc />
    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated ?? false;

    /// <inheritdoc />
    public string UserId =>
        Principal?.FindFirst(SubjectClaim)?.Value
        ?? Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    /// <inheritdoc />
    public string DisplayName => Principal?.FindFirst(NameClaim)?.Value ?? string.Empty;

    /// <inheritdoc />
    public string Email => Principal?.FindFirst(EmailClaim)?.Value ?? string.Empty;

    /// <inheritdoc />
    public Guid? TenantId => tenantContext.IsResolved ? tenantContext.TenantId : null;

    /// <inheritdoc />
    public bool IsGlobalAdministrator => PermissionClaim.IsGlobalAdministrator(Principal);

    /// <inheritdoc />
    public IReadOnlyCollection<string> Capabilities => PermissionClaim.Read(Principal);
}
