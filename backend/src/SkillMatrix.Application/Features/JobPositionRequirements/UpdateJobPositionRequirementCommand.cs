using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Replaces the writable fields of a job position requirement.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="JobPositionLevelId">Identifier of the level the requirement belongs to.</param>
/// <param name="SkillId">Identifier of the required skill.</param>
/// <param name="MinimumProficiency">Lowest proficiency that satisfies the requirement.</param>
/// <param name="IsMandatory">Whether the requirement must be met rather than merely preferred.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateJobPositionRequirementCommand(
    Guid Id,
    Guid JobPositionLevelId,
    Guid SkillId,
    string MinimumProficiency,
    bool IsMandatory,
    byte[] RowVersion) : ICommand<JobPositionRequirementResult>, ITenantScopedRequest;
