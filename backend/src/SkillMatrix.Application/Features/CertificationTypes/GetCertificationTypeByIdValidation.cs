using FluentValidation;

namespace SkillMatrix.Application.Features.CertificationTypes;

/// <summary>Validates <see cref="GetCertificationTypeByIdQuery" />.</summary>
public sealed class GetCertificationTypeByIdValidation : AbstractValidator<GetCertificationTypeByIdQuery>
{
    /// <summary>Creates the rules for reading one certification type.</summary>
    public GetCertificationTypeByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
