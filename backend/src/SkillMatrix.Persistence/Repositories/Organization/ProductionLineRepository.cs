using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Persistence.Repositories.Organization;

/// <summary>Data access for production lines of a department. Code is unique within its department.</summary>
public sealed class ProductionLineRepository : CatalogRepositoryBase<ProductionLine>, IProductionLineRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public ProductionLineRepository(SkillMatrixDbContext context)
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
            line => line.Code == code
                && line.DepartmentId == scopeId
                && (excludingId == null || line.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    public Task<Guid?> ResolvePlantIdAsync(Guid id, CancellationToken cancellationToken) =>
        Set.Where(line => line.Id == id)
            .Select(line => (Guid?)line.Department!.Area!.PlantId)
            .FirstOrDefaultAsync(cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<ProductionLine> ApplyParentFilter(IQueryable<ProductionLine> query, Guid? parentId) =>
        parentId is { } departmentId ? query.Where(line => line.DepartmentId == departmentId) : query;

    /// <inheritdoc />
    protected override IQueryable<ProductionLine> ApplySearch(IQueryable<ProductionLine> query, string search) =>
        query.Where(line => line.Name.Contains(search) || line.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<ProductionLine> Sort(IQueryable<ProductionLine> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(line => line.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(line => line.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(line => line.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(line => line.CreatedOn),
            (_, false) => query.OrderBy(line => line.Name),
            (_, true) => query.OrderByDescending(line => line.Name),
        };
}
