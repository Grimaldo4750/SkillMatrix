using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Creates a job position of a department.</summary>
/// <param name="DepartmentId">Identifier of the department the job position belongs to.</param>
/// <param name="Code">Short code, unique within the department.</param>
/// <param name="Name">Common name of the job position.</param>
/// <param name="Description">Optional explanation of the responsibilities it carries.</param>
public sealed record CreateJobPositionCommand(Guid DepartmentId, string Code, string Name, string? Description)
    : ICommand<JobPositionResult>, ITenantScopedRequest;
