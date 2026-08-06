using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Validates one coverage requirement submitted inline with a new critical skill.</summary>
public sealed class CreateSkillCoverageRequirementInputValidation
    : AbstractValidator<CreateSkillCoverageRequirementInput>
{
    /// <summary>Creates the structural rules for one inline coverage requirement.</summary>
    /// <param name="productionLines">Used to confirm the referenced production line exists.</param>
    /// <param name="shifts">Used to confirm the referenced shift exists.</param>
    public CreateSkillCoverageRequirementInputValidation(
        IProductionLineRepository productionLines,
        IShiftRepository shifts)
    {
        RuleFor(input => input.ProductionLineId)
            .NotEmpty().WithMessage("validation.skillCoverageRequirement.productionLineId.required")
            .MustAsync((id, cancellationToken) => productionLines.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skillCoverageRequirement.productionLineId.notFound");

        RuleFor(input => input.ShiftId)
            .NotEmpty().WithMessage("validation.skillCoverageRequirement.shiftId.required")
            .MustAsync((id, cancellationToken) => shifts.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skillCoverageRequirement.shiftId.notFound");

        RuleFor(input => input.MinimumProficiency)
            .Must(ProficiencyLevels.IsKnown)
            .WithMessage("validation.skillCoverageRequirement.minimumProficiency.unknown");

        RuleFor(input => input.MinimumQualifiedHeadcount)
            .GreaterThan(0)
            .WithMessage("validation.skillCoverageRequirement.minimumQualifiedHeadcount.mustBePositive");
    }
}
