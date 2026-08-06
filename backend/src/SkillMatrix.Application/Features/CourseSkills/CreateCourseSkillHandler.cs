using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Links a skill to a course, rejecting a skill already linked to it.</summary>
public sealed class CreateCourseSkillHandler : ICommandHandler<CreateCourseSkillCommand, CourseSkillResult>
{
    private readonly ICourseSkillRepository courseSkills;

    /// <summary>Creates the handler over the course-skill repository.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    public CreateCourseSkillHandler(ICourseSkillRepository courseSkills) => this.courseSkills = courseSkills;

    /// <inheritdoc />
    public async ValueTask<CourseSkillResult> Handle(CreateCourseSkillCommand command, CancellationToken cancellationToken)
    {
        if (await courseSkills.IsLinkedAsync(command.CourseId, command.SkillId, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.courseSkill.skillId.notUnique");
        }

        var courseSkill = new CourseSkill
        {
            CourseId = command.CourseId,
            SkillId = command.SkillId,
            GrantedProficiency = ProficiencyLevels.Parse(command.GrantedProficiency),
        };

        courseSkills.Add(courseSkill);

        return courseSkill.Adapt<CourseSkillResult>();
    }
}
