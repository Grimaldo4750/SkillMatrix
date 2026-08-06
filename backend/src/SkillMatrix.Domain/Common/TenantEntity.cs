namespace SkillMatrix.Domain.Common;

/// <summary>
/// Base for every entity that belongs to one organization. It adds the owning organization to
/// the entity base contract and nothing else, so that placing an entity behind the tenant
/// partition is a single change to what it derives from rather than a member repeated on every
/// type.
/// </summary>
public abstract class TenantEntity : Entity, ITenantScoped
{
    /// <inheritdoc />
    public Guid TenantId { get; protected set; }

    /// <inheritdoc />
    public void StampTenant(Guid tenantId) => TenantId = tenantId;
}
