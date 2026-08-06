using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Adds a level to a job position.</summary>
/// <param name="JobPositionId">Identifier of the job position the level belongs to.</param>
/// <param name="Code">Short code, unique within the job position.</param>
/// <param name="Name">Common name of the level.</param>
/// <param name="Ordinal">Progression order within the job position. Unique within it, greater than zero.</param>
public sealed record CreateJobPositionLevelCommand(Guid JobPositionId, string Code, string Name, int Ordinal)
    : ICommand<JobPositionLevelResult>, ITenantScopedRequest;
