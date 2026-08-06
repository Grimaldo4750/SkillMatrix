using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Validates <see cref="GetMixedCommissionByIdQuery" />.</summary>
public sealed class GetMixedCommissionByIdValidation : AbstractValidator<GetMixedCommissionByIdQuery>
{
    /// <summary>Creates the rules for reading one mixed commission.</summary>
    public GetMixedCommissionByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
