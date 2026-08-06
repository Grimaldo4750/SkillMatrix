using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Reads one course-skill link by identifier.</summary>
public sealed class GetCourseSkillByIdHandler : IQueryHandler<GetCourseSkillByIdQuery, CourseSkillResult>
{
    private readonly ICourseSkillRepository courseSkills;

    /// <summary>Creates the handler over the course-skill repository.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    public GetCourseSkillByIdHandler(ICourseSkillRepository courseSkills) => this.courseSkills = courseSkills;

    /// <inheritdoc />
    public async ValueTask<CourseSkillResult> Handle(GetCourseSkillByIdQuery query, CancellationToken cancellationToken)
    {
        var courseSkill = await courseSkills.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CourseSkill), query.Id);

        return courseSkill.Adapt<CourseSkillResult>();
    }
}
