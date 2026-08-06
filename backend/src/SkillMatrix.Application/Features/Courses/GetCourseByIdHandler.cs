using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Reads one course by identifier.</summary>
public sealed class GetCourseByIdHandler : IQueryHandler<GetCourseByIdQuery, CourseResult>
{
    private readonly ICourseRepository courses;

    /// <summary>Creates the handler over the course repository.</summary>
    /// <param name="courses">Data access for training courses.</param>
    public GetCourseByIdHandler(ICourseRepository courses) => this.courses = courses;

    /// <inheritdoc />
    public async ValueTask<CourseResult> Handle(GetCourseByIdQuery query, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Course), query.Id);

        return course.Adapt<CourseResult>();
    }
}
