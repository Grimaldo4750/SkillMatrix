using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Replaces the writable fields of a course-skill link, rejecting a skill already linked to the course.</summary>
public sealed class UpdateCourseSkillHandler : ICommandHandler<UpdateCourseSkillCommand, CourseSkillResult>
{
    private readonly ICourseSkillRepository courseSkills;

    /// <summary>Creates the handler over the course-skill repository.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    public UpdateCourseSkillHandler(ICourseSkillRepository courseSkills) => this.courseSkills = courseSkills;

    /// <inheritdoc />
    public async ValueTask<CourseSkillResult> Handle(UpdateCourseSkillCommand command, CancellationToken cancellationToken)
    {
        var courseSkill = await courseSkills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CourseSkill), command.Id);

        if (await courseSkills.IsLinkedAsync(command.CourseId, command.SkillId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.courseSkill.skillId.notUnique");
        }

        courseSkills.SetExpectedVersion(courseSkill, command.RowVersion);

        courseSkill.CourseId = command.CourseId;
        courseSkill.SkillId = command.SkillId;
        courseSkill.GrantedProficiency = ProficiencyLevels.Parse(command.GrantedProficiency);

        courseSkills.Update(courseSkill);

        return courseSkill.Adapt<CourseSkillResult>();
    }
}
