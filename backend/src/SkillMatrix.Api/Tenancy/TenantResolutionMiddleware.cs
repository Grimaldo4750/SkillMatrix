using SkillMatrix.Api.Authentication;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;

namespace SkillMatrix.Api.Tenancy;

/// <summary>
/// Resolves the organization the current request runs within, after the caller has been
/// authenticated and before any endpoint executes.
///
/// For an ordinary caller the signed claim wins absolutely and the nomination header is not
/// consulted at all. That is what makes accepting the header safe: without the rule, anyone
/// could reach another organization's records by setting it. Only a global administrator may
/// nominate an organization, and nominating none leaves the request unresolved, which grants
/// visibility across all of them for reading and refuses every write.
/// </summary>
public sealed class TenantResolutionMiddleware
{
    /// <summary>Header a global administrator nominates an organization with.</summary>
    public const string TenantHeader = "X-Tenant-ID";

    private const string TenantClaim = "tenant_id";

    private readonly RequestDelegate next;

    /// <summary>Creates the middleware over the rest of the pipeline.</summary>
    /// <param name="next">The rest of the request pipeline.</param>
    public TenantResolutionMiddleware(RequestDelegate next) => this.next = next;

    /// <summary>Resolves the organization and hands the request on.</summary>
    /// <param name="context">The request being handled.</param>
    /// <param name="tenantContext">The per-request holder the resolution is written to.</param>
    /// <returns>A task that completes when the request has been handled.</returns>
    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(tenantContext);

        var user = context.User;

        if (user.Identity?.IsAuthenticated == true)
        {
            var isGlobalAdministrator = PermissionClaim.IsGlobalAdministrator(user);

            if (isGlobalAdministrator)
            {
                ApplyNominatedTenant(context, tenantContext);
            }
            else if (Guid.TryParse(user.FindFirst(TenantClaim)?.Value, out var claimedTenant))
            {
                tenantContext.Set(claimedTenant);
            }
        }

        await next(context);
    }

    private static void ApplyNominatedTenant(HttpContext context, TenantContext tenantContext)
    {
        if (!context.Request.Headers.TryGetValue(TenantHeader, out var headerValues))
        {
            return;
        }

        var nominated = headerValues.ToString();

        if (string.IsNullOrWhiteSpace(nominated))
        {
            return;
        }

        if (!Guid.TryParse(nominated, out var nominatedTenant))
        {
            throw new ValidationFailedException([new FieldError("xTenantId", "error.tenant.invalid")]);
        }

        tenantContext.Set(nominatedTenant);
    }
}
