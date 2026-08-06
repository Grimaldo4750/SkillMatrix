using FluentValidation;

namespace SkillMatrix.Application.Features.DocumentTypes;

/// <summary>Validates the structure of an <see cref="UpdateDocumentTypeCommand" />.</summary>
public sealed class UpdateDocumentTypeValidation : AbstractValidator<UpdateDocumentTypeCommand>
{
    /// <summary>Creates the structural rules for replacing a document type.</summary>
    public UpdateDocumentTypeValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.documentType.code.required")
            .MaximumLength(32).WithMessage("validation.documentType.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.documentType.name.required")
            .MaximumLength(200).WithMessage("validation.documentType.name.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
