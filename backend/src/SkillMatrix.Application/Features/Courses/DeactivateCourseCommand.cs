using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Deactivates a course. The row is never removed.</summary>
/// <param name="Id">Identifier of the course.</param>
/// <param name="Reason">Why the course is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateCourseCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<CourseResult>, IReasonedCommand, ITenantScopedRequest;
