using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>Data access for groupings of skills. Code is unique across all categories.</summary>
public sealed class SkillCategoryRepository : CatalogRepositoryBase<SkillCategory>, ISkillCategoryRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public SkillCategoryRepository(SkillMatrixDbContext context)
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
            category => category.Code == code && (excludingId == null || category.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<SkillCategory> ApplySearch(IQueryable<SkillCategory> query, string search) =>
        query.Where(category => category.Name.Contains(search) || category.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<SkillCategory> Sort(IQueryable<SkillCategory> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(category => category.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(category => category.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(category => category.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(category => category.CreatedOn),
            (_, false) => query.OrderBy(category => category.Name),
            (_, true) => query.OrderByDescending(category => category.Name),
        };
}
