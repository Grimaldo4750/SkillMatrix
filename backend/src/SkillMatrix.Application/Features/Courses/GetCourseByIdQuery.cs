using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Reads one course by identifier.</summary>
/// <param name="Id">Identifier of the course.</param>
public sealed record GetCourseByIdQuery(Guid Id) : IQuery<CourseResult>, ITenantScopedRequest;
