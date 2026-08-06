using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates the structure of a <see cref="DeactivateSkillCategoryCommand" />.</summary>
public sealed class DeactivateSkillCategoryValidation : AbstractValidator<DeactivateSkillCategoryCommand>
{
    /// <summary>Creates the structural rules for deactivating a skill category.</summary>
    public DeactivateSkillCategoryValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
