using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Replaces the writable fields of a course-skill link.</summary>
/// <param name="Id">Identifier of the link.</param>
/// <param name="CourseId">Identifier of the granting course.</param>
/// <param name="SkillId">Identifier of the granted skill.</param>
/// <param name="GrantedProficiency">Proficiency a passing participant is granted on the skill.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateCourseSkillCommand(
    Guid Id,
    Guid CourseId,
    Guid SkillId,
    string GrantedProficiency,
    byte[] RowVersion) : ICommand<CourseSkillResult>, ITenantScopedRequest;
