using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for work centres. Code is unique across the whole system.</summary>
public sealed class PlantRepository : CatalogRepositoryBase<Plant>, IPlantRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public PlantRepository(SkillMatrixDbContext context)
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
            plant => plant.Code == code && (excludingId == null || plant.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Plant> ApplySearch(IQueryable<Plant> query, string search) =>
        query.Where(plant => plant.Name.Contains(search) || plant.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Plant> Sort(IQueryable<Plant> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(plant => plant.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(plant => plant.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(plant => plant.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(plant => plant.CreatedOn),
            (_, false) => query.OrderBy(plant => plant.Name),
            (_, true) => query.OrderByDescending(plant => plant.Name),
        };
}
