using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>
/// Restores a deactivated course-skill link, rejecting the request when its course or skill is
/// inactive.
/// </summary>
public sealed class ActivateCourseSkillHandler : ICommandHandler<ActivateCourseSkillCommand, CourseSkillResult>
{
    private readonly ICourseSkillRepository courseSkills;
    private readonly ICourseRepository courses;
    private readonly ISkillRepository skills;

    /// <summary>Creates the handler over the course-skill, course, and skill repositories.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    /// <param name="courses">Data access for training courses, used to check the course's state.</param>
    /// <param name="skills">Data access for skills, used to check the skill's state.</param>
    public ActivateCourseSkillHandler(
        ICourseSkillRepository courseSkills,
        ICourseRepository courses,
        ISkillRepository skills)
    {
        this.courseSkills = courseSkills;
        this.courses = courses;
        this.skills = skills;
    }

    /// <inheritdoc />
    public async ValueTask<CourseSkillResult> Handle(
        ActivateCourseSkillCommand command,
        CancellationToken cancellationToken)
    {
        var courseSkill = await courseSkills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CourseSkill), command.Id);

        if (courseSkill.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var course = await courses.GetByIdAsync(courseSkill.CourseId, cancellationToken);
        var skill = await skills.GetByIdAsync(courseSkill.SkillId, cancellationToken);

        if (course is null || !course.IsActive || skill is null || !skill.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        courseSkills.SetExpectedVersion(courseSkill, command.RowVersion);
        courseSkill.Activate();
        courseSkills.Update(courseSkill);

        return courseSkill.Adapt<CourseSkillResult>();
    }
}
