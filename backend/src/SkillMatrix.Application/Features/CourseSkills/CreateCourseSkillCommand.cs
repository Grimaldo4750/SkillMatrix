using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Links a skill to a course, stating the proficiency the course grants.</summary>
/// <param name="CourseId">Identifier of the granting course.</param>
/// <param name="SkillId">Identifier of the granted skill.</param>
/// <param name="GrantedProficiency">Proficiency a passing participant is granted on the skill.</param>
public sealed record CreateCourseSkillCommand(Guid CourseId, Guid SkillId, string GrantedProficiency)
    : ICommand<CourseSkillResult>, ITenantScopedRequest;
