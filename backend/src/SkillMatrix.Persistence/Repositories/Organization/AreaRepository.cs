using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for areas of a work centre. Code is unique within its plant.</summary>
public sealed class AreaRepository : CatalogRepositoryBase<Area>, IAreaRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public AreaRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            area => area.Code == code
                && area.PlantId == scopeId
                && (excludingId == null || area.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Area> ApplyParentFilter(IQueryable<Area> query, Guid? parentId) =>
        parentId is { } plantId ? query.Where(area => area.PlantId == plantId) : query;

    /// <inheritdoc />
    protected override IQueryable<Area> ApplySearch(IQueryable<Area> query, string search) =>
        query.Where(area => area.Name.Contains(search) || area.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Area> Sort(IQueryable<Area> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(area => area.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(area => area.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(area => area.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(area => area.CreatedOn),
            (_, false) => query.OrderBy(area => area.Name),
            (_, true) => query.OrderByDescending(area => area.Name),
        };
}
