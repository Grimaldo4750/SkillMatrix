using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Persistence;

/// <summary>
/// The organization context used when there is no request to resolve one from — design-time
/// model building, migrations, and scaffolding. It reports nothing resolved, which the tenant
/// query filter treats as a pass-through, so tooling sees the whole model and every row rather
/// than failing for want of a caller.
/// </summary>
public sealed class NullTenantContext : ITenantContext
{
    /// <inheritdoc />
    public Guid TenantId => Guid.Empty;

    /// <inheritdoc />
    public bool IsResolved => false;
}
