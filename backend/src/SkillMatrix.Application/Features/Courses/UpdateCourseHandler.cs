using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Replaces the writable fields of a course, rejecting a code already in use.</summary>
public sealed class UpdateCourseHandler : ICommandHandler<UpdateCourseCommand, CourseResult>
{
    private readonly ICourseRepository courses;

    /// <summary>Creates the handler over the course repository.</summary>
    /// <param name="courses">Data access for training courses.</param>
    public UpdateCourseHandler(ICourseRepository courses) => this.courses = courses;

    /// <inheritdoc />
    public async ValueTask<CourseResult> Handle(UpdateCourseCommand command, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), command.Id);

        if (await courses.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.course.code.notUnique");
        }

        courses.SetExpectedVersion(course, command.RowVersion);

        course.Code = command.Code;
        course.Name = command.Name;
        course.Description = command.Description;
        course.DurationHours = command.DurationHours;
        course.Modality = CourseModalities.Parse(command.Modality);
        course.ThematicAreaId = command.ThematicAreaId;
        course.SpecificOccupationId = command.SpecificOccupationId;
        course.IsLegallyMandatory = command.IsLegallyMandatory;
        course.ValidityMonths = command.ValidityMonths;

        courses.Update(course);

        return course.Adapt<CourseResult>();
    }
}
