using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>
/// Adds a minimum-staffing requirement to a skill, rejecting one already recorded for the same
/// production line and shift.
/// </summary>
public sealed class CreateSkillCoverageRequirementHandler
    : ICommandHandler<CreateSkillCoverageRequirementCommand, SkillCoverageRequirementResult>
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements;

    /// <summary>Creates the handler over the coverage requirement repository.</summary>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    public CreateSkillCoverageRequirementHandler(ISkillCoverageRequirementRepository coverageRequirements) =>
        this.coverageRequirements = coverageRequirements;

    /// <inheritdoc />
    public async ValueTask<SkillCoverageRequirementResult> Handle(
        CreateSkillCoverageRequirementCommand command,
        CancellationToken cancellationToken)
    {
        if (await coverageRequirements.ExistsForAsync(
            command.SkillId, command.ProductionLineId, command.ShiftId, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.skillCoverageRequirement.lineAndShift.notUnique");
        }

        var requirement = new SkillCoverageRequirement
        {
            SkillId = command.SkillId,
            ProductionLineId = command.ProductionLineId,
            ShiftId = command.ShiftId,
            MinimumProficiency = ProficiencyLevels.Parse(command.MinimumProficiency),
            MinimumQualifiedHeadcount = command.MinimumQualifiedHeadcount,
        };

        coverageRequirements.Add(requirement);

        return requirement.Adapt<SkillCoverageRequirementResult>();
    }
}
