using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Restores a deactivated course-skill link to the active state.</summary>
/// <param name="Id">Identifier of the link.</param>
/// <param name="Reason">Why the link is being reactivated.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record ActivateCourseSkillCommand(Guid Id, string Reason, byte[] RowVersion)
    : ICommand<CourseSkillResult>, IReasonedCommand, ITenantScopedRequest;
