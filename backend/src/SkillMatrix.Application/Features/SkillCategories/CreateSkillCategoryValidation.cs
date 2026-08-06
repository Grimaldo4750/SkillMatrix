using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates the structure of a <see cref="CreateSkillCategoryCommand" />.</summary>
public sealed class CreateSkillCategoryValidation : AbstractValidator<CreateSkillCategoryCommand>
{
    /// <summary>Creates the structural rules for a new skill category.</summary>
    public CreateSkillCategoryValidation()
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.skillCategory.code.required").MaximumLength(32).WithMessage("validation.skillCategory.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.skillCategory.name.required").MaximumLength(200).WithMessage("validation.skillCategory.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.skillCategory.description.maxLength");
    }
}
