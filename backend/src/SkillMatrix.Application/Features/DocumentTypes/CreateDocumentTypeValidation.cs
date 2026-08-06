using FluentValidation;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates the structure of a <see cref="CreateDocumentTypeCommand" />.</summary>
public sealed class CreateDocumentTypeValidation : AbstractValidator<CreateDocumentTypeCommand>
{
    /// <summary>Creates the structural rules for a new document type.</summary>
    public CreateDocumentTypeValidation()
    {
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.documentType.code.required")
            .MaximumLength(32).WithMessage("validation.documentType.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.documentType.name.required")
            .MaximumLength(200).WithMessage("validation.documentType.name.maxLength");
    }
}
