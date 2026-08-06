using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Removes a course-skill link.</summary>
public sealed class DeleteCourseSkillHandler : ICommandHandler<DeleteCourseSkillCommand, Unit>
{
    private readonly ICourseSkillRepository courseSkills;

    /// <summary>Creates the handler over the course-skill repository.</summary>
    /// <param name="courseSkills">Data access for the skills a course grants.</param>
    public DeleteCourseSkillHandler(ICourseSkillRepository courseSkills) => this.courseSkills = courseSkills;

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteCourseSkillCommand command, CancellationToken cancellationToken)
    {
        var courseSkill = await courseSkills.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(CourseSkill), command.Id);

        courseSkills.SetExpectedVersion(courseSkill, command.RowVersion);
        courseSkills.Remove(courseSkill);

        return Unit.Value;
    }
}
