using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Persistence.Repositories.Evidence;

/// <summary>
/// Append-only data access for the audit trail. No update and no removal is exposed; every path
/// through this class only ever adds a row.
/// </summary>
public sealed class AuditEntryRepository : IAuditEntryRepository
{
    private readonly DbSet<AuditEntry> set;

    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public AuditEntryRepository(SkillMatrixDbContext context) => set = context.Set<AuditEntry>();

    /// <inheritdoc />
    public void Append(AuditEntry entry) => set.Add(entry);

    /// <inheritdoc />
    public async Task<IReadOnlyList<AuditEntry>> GetHistoryAsync(
        string entityType,
        Guid entityId,
        CancellationToken cancellationToken) =>
        await set.AsNoTracking()
            .Where(entry => entry.EntityType == entityType && entry.EntityId == entityId)
            .OrderByDescending(entry => entry.OccurredOn)
            .ToListAsync(cancellationToken);
}
