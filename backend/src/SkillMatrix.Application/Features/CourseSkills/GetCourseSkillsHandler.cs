using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Lists the skills a course grants for the requested page.</summary>
public sealed class GetCourseSkillsHandler : IQueryHandler<GetCourseSkillsQuery, PagedPayload<CourseSkillResult>>
{
    private readonly ICourseSkillRepository courseSkills;

    /// <summary>Creates the handler over the course-skill repository.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    public GetCourseSkillsHandler(ICourseSkillRepository courseSkills) => this.courseSkills = courseSkills;

    /// <inheritdoc />
    public async ValueTask<PagedPayload<CourseSkillResult>> Handle(
        GetCourseSkillsQuery query,
        CancellationToken cancellationToken)
    {
        var criteria = new CatalogQuery(
            query.PageIndex,
            query.PageSize,
            query.Search,
            query.IsActive,
            query.CourseId,
            CatalogSortFields.Parse(query.SortBy),
            query.SortDescending);

        var page = await courseSkills.GetPageAsync(criteria, cancellationToken);

        return new PagedPayload<CourseSkillResult>(
            page.Items.Adapt<List<CourseSkillResult>>(), page.TotalCount, page.PageIndex, page.PageSize);
    }
}
