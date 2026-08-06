using FluentValidation;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates <see cref="GetDocumentTypeByIdQuery" />.</summary>
public sealed class GetDocumentTypeByIdValidation : AbstractValidator<GetDocumentTypeByIdQuery>
{
    /// <summary>Creates the rules for reading one document type.</summary>
    public GetDocumentTypeByIdValidation() => RuleFor(query => query.Id).NotEmpty().WithMessage("validation.catalog.id.required");
}
