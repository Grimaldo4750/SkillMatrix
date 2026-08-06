using FluentValidation;

namespace SkillMatrix.Application.Features.Skills;

/// <summary>Validates <see cref="GetSkillByIdQuery" />.</summary>
public sealed class GetSkillByIdValidation : AbstractValidator<GetSkillByIdQuery>
{
    /// <summary>Creates the rules for reading one skill.</summary>
    public GetSkillByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
