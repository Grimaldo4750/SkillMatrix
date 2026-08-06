using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for job positions of a department. Code is unique within its department.</summary>
public sealed class JobPositionRepository : CatalogRepositoryBase<JobPosition>, IJobPositionRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public JobPositionRepository(SkillMatrixDbContext context)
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
            position => position.Code == code
                && position.DepartmentId == scopeId
                && (excludingId == null || position.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<JobPosition> ApplyParentFilter(IQueryable<JobPosition> query, Guid? parentId) =>
        parentId is { } departmentId ? query.Where(position => position.DepartmentId == departmentId) : query;

    /// <inheritdoc />
    protected override IQueryable<JobPosition> ApplySearch(IQueryable<JobPosition> query, string search) =>
        query.Where(position => position.Name.Contains(search) || position.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<JobPosition> Sort(IQueryable<JobPosition> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(position => position.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(position => position.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(position => position.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(position => position.CreatedOn),
            (_, false) => query.OrderBy(position => position.Name),
            (_, true) => query.OrderByDescending(position => position.Name),
        };
}
