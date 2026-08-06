using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Api.Tenancy;

/// <summary>
/// Holds the organization resolved for the current request. It is written exactly once, by the
/// resolution middleware, before any endpoint runs, and is read-only to everything else through
/// <see cref="ITenantContext" />.
/// </summary>
public sealed class TenantContext : ITenantContext
{
    /// <inheritdoc />
    public Guid TenantId { get; private set; }

    /// <inheritdoc />
    public bool IsResolved { get; private set; }

    /// <summary>Records the organization the current request runs within.</summary>
    /// <param name="tenantId">Identifier of the resolved organization.</param>
    public void Set(Guid tenantId)
    {
        TenantId = tenantId;
        IsResolved = true;
    }
}
