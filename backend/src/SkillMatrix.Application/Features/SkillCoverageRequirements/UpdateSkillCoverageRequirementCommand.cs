using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Replaces the writable fields of a coverage requirement.</summary>
/// <param name="Id">Identifier of the requirement.</param>
/// <param name="SkillId">Identifier of the constrained skill.</param>
/// <param name="ProductionLineId">Identifier of the production line the requirement applies to.</param>
/// <param name="ShiftId">Identifier of the shift the requirement applies to.</param>
/// <param name="MinimumProficiency">Lowest ILUO proficiency that counts towards the requirement.</param>
/// <param name="MinimumQualifiedHeadcount">How many workers must reach the minimum proficiency.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateSkillCoverageRequirementCommand(
    Guid Id,
    Guid SkillId,
    Guid ProductionLineId,
    Guid ShiftId,
    string MinimumProficiency,
    int MinimumQualifiedHeadcount,
    byte[] RowVersion) : ICommand<SkillCoverageRequirementResult>, ITenantScopedRequest;
