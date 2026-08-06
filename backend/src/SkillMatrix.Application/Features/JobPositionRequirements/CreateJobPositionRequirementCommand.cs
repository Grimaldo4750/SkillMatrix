using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.JobPositionRequirements;

/// <summary>Adds a required skill to a job position level.</summary>
/// <param name="JobPositionLevelId">Identifier of the level the requirement belongs to.</param>
/// <param name="SkillId">Identifier of the required skill.</param>
/// <param name="MinimumProficiency">Lowest proficiency that satisfies the requirement.</param>
/// <param name="IsMandatory">Whether the requirement must be met rather than merely preferred.</param>
public sealed record CreateJobPositionRequirementCommand(
    Guid JobPositionLevelId,
    Guid SkillId,
    string MinimumProficiency,
    bool IsMandatory) : ICommand<JobPositionRequirementResult>, ITenantScopedRequest;
