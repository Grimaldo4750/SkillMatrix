using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates the structure of a <see cref="DeleteSkillCategoryCommand" />.</summary>
public sealed class DeleteSkillCategoryValidation : AbstractValidator<DeleteSkillCategoryCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a skill category.</summary>
    public DeleteSkillCategoryValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
