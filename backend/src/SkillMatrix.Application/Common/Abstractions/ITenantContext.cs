namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// The organization the current operation runs within. It is resolved once per request from the
/// caller's token, and is the only thing the persistence layer consults when restricting a read
/// or stamping a write, so no handler and no query has to remember to partition for itself.
/// </summary>
public interface ITenantContext
{
    /// <summary>
    /// The resolved organization. Meaningful only while <see cref="IsResolved" /> is
    /// <see langword="true" />.
    /// </summary>
    Guid TenantId { get; }

    /// <summary>
    /// Indicates whether an organization was resolved for this operation. It is
    /// <see langword="false" /> for a global administrator who nominated none, which is what
    /// grants them visibility across all organizations, and for design-time model building,
    /// which runs outside any request.
    /// </summary>
    bool IsResolved { get; }
}
