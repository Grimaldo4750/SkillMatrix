using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>
/// Restores a deactivated course. A course references official catalogs rather than descending
/// from a single structural parent, so there is no parent-inactive rule to check here.
/// </summary>
public sealed class ActivateCourseHandler : ICommandHandler<ActivateCourseCommand, CourseResult>
{
    private readonly ICourseRepository courses;

    /// <summary>Creates the handler over the course repository.</summary>
    /// <param name="courses">Data access for training courses.</param>
    public ActivateCourseHandler(ICourseRepository courses) => this.courses = courses;

    /// <inheritdoc />
    public async ValueTask<CourseResult> Handle(ActivateCourseCommand command, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), command.Id);

        if (course.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        courses.SetExpectedVersion(course, command.RowVersion);
        course.Activate();
        courses.Update(course);

        return course.Adapt<CourseResult>();
    }
}
