using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Lists courses for the requested page.</summary>
public sealed class GetCoursesHandler : IQueryHandler<GetCoursesQuery, PagedPayload<CourseResult>>
{
    private readonly ICourseRepository courses;

    /// <summary>Creates the handler over the course repository.</summary>
    /// <param name="courses">Data access for training courses.</param>
    public GetCoursesHandler(ICourseRepository courses) => this.courses = courses;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<CourseResult>> Handle(GetCoursesQuery query, CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            ParentId: null,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await courses.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<CourseResult>(
            page.Items.Adapt<List<CourseResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
