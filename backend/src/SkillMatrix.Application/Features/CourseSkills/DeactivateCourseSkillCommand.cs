using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Deactivates a course-skill link. The row is never removed.</summary>
/// <param name="Id">Identifier of the link.</param>
/// <param name="Reason">Why the link is being deactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeactivateCourseSkillCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<CourseSkillResult>, IReasonedCommand, ITenantScopedRequest;
