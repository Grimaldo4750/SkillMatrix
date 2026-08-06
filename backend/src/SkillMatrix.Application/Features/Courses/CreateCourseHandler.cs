using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Creates a training course, rejecting a code already in use.</summary>
public sealed class CreateCourseHandler : ICommandHandler<CreateCourseCommand, CourseResult>
{
    private readonly ICourseRepository courses;

    /// <summary>Creates the handler over the course repository.</summary>
    /// <param name="courses">Data access for training courses.</param>
    public CreateCourseHandler(ICourseRepository courses) => this.courses = courses;

    /// <inheritdoc />
    public async ValueTask<CourseResult> Handle(CreateCourseCommand command, CancellationToken cancellationToken)
    {
        if (await courses.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.course.code.notUnique");
        }

        var course = new Course
        {
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
            DurationHours = command.DurationHours,
            Modality = CourseModalities.Parse(command.Modality),
            ThematicAreaId = command.ThematicAreaId,
            SpecificOccupationId = command.SpecificOccupationId,
            IsLegallyMandatory = command.IsLegallyMandatory,
            ValidityMonths = command.ValidityMonths,
        };

        courses.Add(course);

        return course.Adapt<CourseResult>();
    }
}
