using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Deactivates a course-skill link, rejecting the request when it is already inactive.</summary>
public sealed class DeactivateCourseSkillHandler : ICommandHandler<DeactivateCourseSkillCommand, CourseSkillResult>
{
    private readonly ICourseSkillRepository courseSkills;

    /// <summary>Creates the handler over the course-skill repository.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    public DeactivateCourseSkillHandler(ICourseSkillRepository courseSkills) => this.courseSkills = courseSkills;

    /// <inheritdoc />
    public async ValueTask<CourseSkillResult> Handle(
        DeactivateCourseSkillCommand command,
        CancellationToken cancellationToken)
    {
        var courseSkill = await courseSkills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CourseSkill), command.Id);

        if (!courseSkill.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        courseSkills.SetExpectedVersion(courseSkill, command.RowVersion);
        courseSkill.Deactivate();
        courseSkills.Update(courseSkill);

        return courseSkill.Adapt<CourseSkillResult>();
    }
}
