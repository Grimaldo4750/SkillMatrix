using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Restores a deactivated course to the active state.</summary>
/// <param name="Id">Identifier of the course.</param>
/// <param name="Reason">Why the course is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateCourseCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<CourseResult>, IReasonedCommand, ITenantScopedRequest;
