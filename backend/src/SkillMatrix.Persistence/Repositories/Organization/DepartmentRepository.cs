using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for departments of an area. Code is unique within its area.</summary>
public sealed class DepartmentRepository : CatalogRepositoryBase<Department>, IDepartmentRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public DepartmentRepository(SkillMatrixDbContext context)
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
            department => department.Code == code
                && department.AreaId == scopeId
                && (excludingId == null || department.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Department> ApplyParentFilter(IQueryable<Department> query, Guid? parentId) =>
        parentId is { } areaId ? query.Where(department => department.AreaId == areaId) : query;

    /// <inheritdoc />
    protected override IQueryable<Department> ApplySearch(IQueryable<Department> query, string search) =>
        query.Where(department => department.Name.Contains(search) || department.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Department> Sort(IQueryable<Department> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(department => department.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(department => department.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(department => department.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(department => department.CreatedOn),
            (_, false) => query.OrderBy(department => department.Name),
            (_, true) => query.OrderByDescending(department => department.Name),
        };
}
