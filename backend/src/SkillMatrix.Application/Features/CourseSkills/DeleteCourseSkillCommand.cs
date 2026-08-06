using Mediator;

namespace SkillMatrix.Application.Features.CourseSkills;

/// <summary>Removes a course-skill link.</summary>
/// <param name="Id">Identifier of the link.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteCourseSkillCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>;
