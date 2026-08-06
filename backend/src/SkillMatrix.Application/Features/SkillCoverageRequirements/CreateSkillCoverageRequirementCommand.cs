using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Adds a minimum-staffing requirement to a skill.</summary>
/// <param name="SkillId">Identifier of the constrained skill.</param>
/// <param name="ProductionLineId">Identifier of the production line the requirement applies to.</param>
/// <param name="ShiftId">Identifier of the shift the requirement applies to.</param>
/// <param name="MinimumProficiency">Lowest ILUO proficiency that counts towards the requirement.</param>
/// <param name="MinimumQualifiedHeadcount">How many workers must reach the minimum proficiency.</param>
public sealed record CreateSkillCoverageRequirementCommand(
    Guid SkillId,
    Guid ProductionLineId,
    Guid ShiftId,
    string MinimumProficiency,
    int MinimumQualifiedHeadcount) : ICommand<SkillCoverageRequirementResult>, ITenantScopedRequest;
