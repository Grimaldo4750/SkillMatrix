using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Removes a course, rejecting the request when any record still references it.</summary>
public sealed class DeleteCourseHandler : ICommandHandler<DeleteCourseCommand, Unit>
{
    private readonly ICourseRepository courses;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the course repository and the dependency guard.</summary>
    /// <param name="courses">Data access for training courses.</param>
    /// <param name="dependencyGuard">Resolves what actively references the course.</param>
    public DeleteCourseHandler(ICourseRepository courses, IDependencyGuard dependencyGuard)
    {
        this.courses = courses;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteCourseCommand command, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Course>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        courses.SetExpectedVersion(course, command.RowVersion);
        courses.Remove(course);

        return Unit.Value;
    }
}
