using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Replaces the writable fields of a job position.</summary>
/// <param name="Id">Identifier of the job position.</param>
/// <param name="DepartmentId">Identifier of the department the job position belongs to.</param>
/// <param name="Code">Short code, unique within the department.</param>
/// <param name="Name">Common name of the job position.</param>
/// <param name="Description">Optional explanation of the responsibilities it carries.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateJobPositionCommand(
    Guid Id,
    Guid DepartmentId,
    string Code,
    string Name,
    string? Description,
    byte[] RowVersion) : ICommand<JobPositionResult>, ITenantScopedRequest;
