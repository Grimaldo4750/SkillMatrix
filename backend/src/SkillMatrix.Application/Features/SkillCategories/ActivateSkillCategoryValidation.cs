using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates the structure of an <see cref="ActivateSkillCategoryCommand" />.</summary>
public sealed class ActivateSkillCategoryValidation : AbstractValidator<ActivateSkillCategoryCommand>
{
    /// <summary>Creates the structural rules for reactivating a skill category.</summary>
    public ActivateSkillCategoryValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Reason).NotEmpty().WithMessage("validation.catalog.reason.required").Length(5, 500).WithMessage("validation.catalog.reason.invalidLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
