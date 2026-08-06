using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>Data access for skills. Code is unique across all skills.</summary>
public sealed class SkillRepository : CatalogRepositoryBase<Skill>, ISkillRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public SkillRepository(SkillMatrixDbContext context)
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
            skill => skill.Code == code && (excludingId == null || skill.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Skill> ApplyParentFilter(IQueryable<Skill> query, Guid? parentId) =>
        parentId is { } categoryId ? query.Where(skill => skill.SkillCategoryId == categoryId) : query;

    /// <inheritdoc />
    protected override IQueryable<Skill> ApplySearch(IQueryable<Skill> query, string search) =>
        query.Where(skill => skill.Name.Contains(search) || skill.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Skill> Sort(IQueryable<Skill> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(skill => skill.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(skill => skill.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(skill => skill.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(skill => skill.CreatedOn),
            (_, false) => query.OrderBy(skill => skill.Name),
            (_, true) => query.OrderByDescending(skill => skill.Name),
        };
}
