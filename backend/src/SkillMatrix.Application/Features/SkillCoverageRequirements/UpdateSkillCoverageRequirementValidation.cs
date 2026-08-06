using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.SkillCoverageRequirements;

/// <summary>Validates the structure of an <see cref="UpdateSkillCoverageRequirementCommand" />.</summary>
public sealed class UpdateSkillCoverageRequirementValidation : AbstractValidator<UpdateSkillCoverageRequirementCommand>
{
    /// <summary>Creates the structural rules for replacing a coverage requirement.</summary>
    /// <param name="skills">Used to confirm the referenced skill exists.</param>
    /// <param name="productionLines">Used to confirm the referenced production line exists.</param>
    /// <param name="shifts">Used to confirm the referenced shift exists.</param>
    public UpdateSkillCoverageRequirementValidation(
        ISkillRepository skills,
        IProductionLineRepository productionLines,
        IShiftRepository shifts)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.SkillId)
            .NotEmpty().WithMessage("validation.skillCoverageRequirement.skillId.required")
            .MustAsync((id, cancellationToken) => skills.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skillCoverageRequirement.skillId.notFound");

        RuleFor(command => command.ProductionLineId)
            .NotEmpty().WithMessage("validation.skillCoverageRequirement.productionLineId.required")
            .MustAsync((id, cancellationToken) => productionLines.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skillCoverageRequirement.productionLineId.notFound");

        RuleFor(command => command.ShiftId)
            .NotEmpty().WithMessage("validation.skillCoverageRequirement.shiftId.required")
            .MustAsync((id, cancellationToken) => shifts.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skillCoverageRequirement.shiftId.notFound");

        RuleFor(command => command.MinimumProficiency)
            .Must(ProficiencyLevels.IsKnown)
            .WithMessage("validation.skillCoverageRequirement.minimumProficiency.unknown");

        RuleFor(command => command.MinimumQualifiedHeadcount)
            .GreaterThan(0)
            .WithMessage("validation.skillCoverageRequirement.minimumQualifiedHeadcount.mustBePositive");
    }
}
