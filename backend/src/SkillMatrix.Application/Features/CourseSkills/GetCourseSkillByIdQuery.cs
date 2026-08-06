using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Reads one course-skill link by identifier.</summary>
/// <param name="Id">Identifier of the link.</param>
public sealed record GetCourseSkillByIdQuery(Guid Id) : IQuery<CourseSkillResult>, ITenantScopedRequest;
