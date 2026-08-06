using FluentValidation;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Validates <see cref="GetMixedCommissionMemberByIdQuery" />.</summary>
public sealed class GetMixedCommissionMemberByIdValidation : AbstractValidator<GetMixedCommissionMemberByIdQuery>
{
    /// <summary>Creates the rules for reading one mixed commission member.</summary>
    public GetMixedCommissionMemberByIdValidation() =>
        RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
