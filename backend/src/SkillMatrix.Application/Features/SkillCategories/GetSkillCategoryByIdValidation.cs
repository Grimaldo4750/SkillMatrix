using FluentValidation;

namespace SkillMatrix.Application.Features.SkillCategories;

/// <summary>Validates <see cref="GetSkillCategoryByIdQuery" />.</summary>
public sealed class GetSkillCategoryByIdValidation : AbstractValidator<GetSkillCategoryByIdQuery>
{
    /// <summary>Creates the rules for reading one skill category.</summary>
    public GetSkillCategoryByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
