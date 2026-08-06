using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Courses;

/// <summary>Removes a course that no other record references.</summary>
/// <param name="Id">Identifier of the course.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record DeleteCourseCommand(Guid Id, byte[] RowVersion) : ICommand<Unit>, ITenantScopedRequest;
