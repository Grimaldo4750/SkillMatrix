using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Persistence.Repositories.Compliance;

/// <summary>
/// Data access for mixed commissions. A commission has no code; it is regulated, so this
/// repository is never asked to hard-delete one, and <see cref="CodeExistsAsync" /> always
/// reports no match.
/// </summary>
public sealed class MixedCommissionRepository : CatalogRepositoryBase<MixedCommission>, IMixedCommissionRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public MixedCommissionRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <inheritdoc />
    public Task<bool> HasCommissionInStatusAsync(
        Guid plantId,
        MixedCommissionStatus status,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            commission => commission.PlantId == plantId
                && commission.Status == status
                && (excludingId == null || commission.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<MixedCommission> ApplyParentFilter(IQueryable<MixedCommission> query, Guid? parentId) =>
        parentId is { } plantId ? query.Where(commission => commission.PlantId == plantId) : query;

    /// <inheritdoc />
    protected override IQueryable<MixedCommission> Sort(IQueryable<MixedCommission> query, CatalogQuery criteria) =>
        criteria.SortDescending
            ? query.OrderByDescending(commission => commission.EstablishedOn)
            : query.OrderBy(commission => commission.EstablishedOn);
}
