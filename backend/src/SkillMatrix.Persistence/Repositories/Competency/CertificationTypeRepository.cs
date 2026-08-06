using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>Data access for kinds of certification. Code is unique across all types.</summary>
public sealed class CertificationTypeRepository : CatalogRepositoryBase<CertificationType>, ICertificationTypeRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public CertificationTypeRepository(SkillMatrixDbContext context)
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
            type => type.Code == code && (excludingId == null || type.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<CertificationType> ApplySearch(IQueryable<CertificationType> query, string search) =>
        query.Where(type => type.Name.Contains(search) || type.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<CertificationType> Sort(IQueryable<CertificationType> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(type => type.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(type => type.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(type => type.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(type => type.CreatedOn),
            (_, false) => query.OrderBy(type => type.Name),
            (_, true) => query.OrderByDescending(type => type.Name),
        };
}
