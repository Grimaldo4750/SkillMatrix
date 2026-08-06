using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates the structure of an <see cref="UpdateSkillCategoryCommand" />.</summary>
public sealed class UpdateSkillCategoryValidation : AbstractValidator<UpdateSkillCategoryCommand>
{
    /// <summary>Creates the structural rules for replacing a skill category.</summary>
    public UpdateSkillCategoryValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.skillCategory.code.required").MaximumLength(32).WithMessage("validation.skillCategory.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.skillCategory.name.required").MaximumLength(200).WithMessage("validation.skillCategory.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.skillCategory.description.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
