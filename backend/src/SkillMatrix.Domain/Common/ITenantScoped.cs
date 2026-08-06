namespace SkillMatrix.Domain.Common;

/// <summary>
/// Marks an entity as belonging to one organization. Implementing this is what places the
/// entity behind the tenant partition: the persistence layer maps the column, applies the
/// filter that restricts every read, and stamps the value on every insert. An entity that does
/// not implement it is shared by every organization, which is correct only for reference data
/// fixed outside this system.
/// </summary>
public interface ITenantScoped
{
    /// <summary>Identifier of the organization the record belongs to.</summary>
    Guid TenantId { get; }

    /// <summary>
    /// Records the owning organization. Applied once, by the persistence layer, on insert, so
    /// that no handler sets it and no value supplied by a caller can reach it.
    /// </summary>
    /// <param name="tenantId">Identifier of the organization the record belongs to.</param>
    void StampTenant(Guid tenantId);
}
