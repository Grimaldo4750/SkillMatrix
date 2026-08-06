using FluentValidation;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>
/// Validates the structure of a <see cref="CreateSkillCommand" />, including that the
/// referenced category exists, the validity-period rule, and the critical-skill
/// coverage rule.
/// </summary>
public sealed class CreateSkillValidation : AbstractValidator<CreateSkillCommand>
{
    /// <summary>Creates the structural rules for a new skill.</summary>
    /// <param name="skillCategories">Used to confirm the referenced category exists.</param>
    /// <param name="productionLines">Used to validate each inline coverage requirement.</param>
    /// <param name="shifts">Used to validate each inline coverage requirement.</param>
    public CreateSkillValidation(
        ISkillCategoryRepository skillCategories,
        IProductionLineRepository productionLines,
        IShiftRepository shifts)
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.skill.code.required").MaximumLength(32).WithMessage("validation.skill.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.skill.name.required").MaximumLength(200).WithMessage("validation.skill.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.skill.description.maxLength");

        RuleFor(command => command.SkillCategoryId)
            .NotEmpty().WithMessage("validation.skill.skillCategoryId.required")
            .MustAsync((id, cancellationToken) => skillCategories.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.skill.skillCategoryId.notFound");

        RuleFor(command => command.ValidityMonths)
            .Must(months => months is > 0)
            .When(command => command.Expires)
            .WithMessage("validation.skill.validityMonths.requiredWhenExpires");

        RuleFor(command => command.ValidityMonths)
            .Must(months => months is null)
            .When(command => !command.Expires)
            .WithMessage("validation.skill.validityMonths.mustBeNullWhenNotExpiring");

        RuleFor(command => command.CoverageRequirements)
            .Must(requirements => requirements.Count > 0)
            .When(command => command.IsCritical)
            .WithMessage("validation.skill.coverageRequirements.requiredWhenCritical");

        RuleFor(command => command.CoverageRequirements)
            .Must(requirements => requirements
                .Select(requirement => (requirement.ProductionLineId, requirement.ShiftId))
                .Distinct()
                .Count() == requirements.Count)
            .WithMessage("validation.skill.coverageRequirements.duplicateLineAndShift");

        RuleForEach(command => command.CoverageRequirements)
            .SetValidator(new CreateSkillCoverageRequirementInputValidation(productionLines, shifts));
    }
}
