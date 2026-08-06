using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>
/// Deactivates a course, rejecting the request when it is already inactive or when active
/// course-skill links or sessions still reference it.
/// </summary>
public sealed class DeactivateCourseHandler : ICommandHandler<DeactivateCourseCommand, CourseResult>
{
    private readonly ICourseRepository courses;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the course repository and the dependency guard.</summary>
    /// <param name="courses">Data access for training courses.</param>
    /// <param name="dependencyGuard">Resolves what actively references the course.</param>
    public DeactivateCourseHandler(ICourseRepository courses, IDependencyGuard dependencyGuard)
    {
        this.courses = courses;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<CourseResult> Handle(DeactivateCourseCommand command, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), command.Id);

        if (!course.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Course>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        courses.SetExpectedVersion(course, command.RowVersion);
        course.Deactivate();
        courses.Update(course);

        return course.Adapt<CourseResult>();
    }
}
