using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>
/// Replaces the writable fields of a coverage requirement, rejecting a line-and-shift pair
/// already used by another requirement of the same skill.
/// </summary>
public sealed class UpdateSkillCoverageRequirementHandler
    : ICommandHandler<UpdateSkillCoverageRequirementCommand, SkillCoverageRequirementResult>
{
    private readonly ISkillCoverageRequirementRepository coverageRequirements;

    /// <summary>Creates the handler over the coverage requirement repository.</summary>
    /// <param name="coverageRequirements">Data access for minimum staffing requirements.</param>
    public UpdateSkillCoverageRequirementHandler(ISkillCoverageRequirementRepository coverageRequirements) =>
        this.coverageRequirements = coverageRequirements;

    /// <inheritdoc />
    public async ValueTask<SkillCoverageRequirementResult> Handle(
        UpdateSkillCoverageRequirementCommand command,
        CancellationToken cancellationToken)
    {
        var requirement = await coverageRequirements.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SkillCoverageRequirement), command.Id);

        if (await coverageRequirements.ExistsForAsync(
            command.SkillId, command.ProductionLineId, command.ShiftId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.skillCoverageRequirement.lineAndShift.notUnique");
        }

        coverageRequirements.SetExpectedVersion(requirement, command.RowVersion);

        requirement.SkillId = command.SkillId;
        requirement.ProductionLineId = command.ProductionLineId;
        requirement.ShiftId = command.ShiftId;
        requirement.MinimumProficiency = ProficiencyLevels.Parse(command.MinimumProficiency);
        requirement.MinimumQualifiedHeadcount = command.MinimumQualifiedHeadcount;

        coverageRequirements.Update(requirement);

        return requirement.Adapt<SkillCoverageRequirementResult>();
    }
}
