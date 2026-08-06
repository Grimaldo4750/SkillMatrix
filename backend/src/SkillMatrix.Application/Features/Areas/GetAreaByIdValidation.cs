using FluentValidation;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Validates <see cref="GetAreaByIdQuery" />.</summary>
public sealed class GetAreaByIdValidation : AbstractValidator<GetAreaByIdQuery>
{
    /// <summary>Creates the rules for reading one area.</summary>
    public GetAreaByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
