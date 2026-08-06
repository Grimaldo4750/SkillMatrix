using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionLevels;

/// <summary>Replaces the writable fields of a job position level.</summary>
/// <param name="Id">Identifier of the level.</param>
/// <param name="JobPositionId">Identifier of the job position the level belongs to.</param>
/// <param name="Code">Short code, unique within the job position.</param>
/// <param name="Name">Common name of the level.</param>
/// <param name="Ordinal">Progression order within the job position. Unique within it, greater than zero.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateJobPositionLevelCommand(
    Guid Id,
    Guid JobPositionId,
    string Code,
    string Name,
    int Ordinal,
    byte[] RowVersion) : ICommand<JobPositionLevelResult>, ITenantScopedRequest;
