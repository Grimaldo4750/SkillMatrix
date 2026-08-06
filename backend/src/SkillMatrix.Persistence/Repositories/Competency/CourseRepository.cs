using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>Data access for training courses. Code is unique across all courses.</summary>
public sealed class CourseRepository : CatalogRepositoryBase<Course>, ICourseRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public CourseRepository(SkillMatrixDbContext context)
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
            course => course.Code == code && (excludingId == null || course.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Course> ApplySearch(IQueryable<Course> query, string search) =>
        query.Where(course => course.Name.Contains(search) || course.Code.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Course> Sort(IQueryable<Course> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(course => course.Code),
            (CatalogSortField.Code, true) => query.OrderByDescending(course => course.Code),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(course => course.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(course => course.CreatedOn),
            (_, false) => query.OrderBy(course => course.Name),
            (_, true) => query.OrderByDescending(course => course.Name),
        };
}
