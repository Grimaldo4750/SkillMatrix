using FluentValidation;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Validates the structure of a <see cref="DeleteDepartmentCommand" />.</summary>
public sealed class DeleteDepartmentValidation : AbstractValidator<DeleteDepartmentCommand>
{
    /// <summary>Creates the structural rules for hard-deleting a department.</summary>
    public DeleteDepartmentValidation()
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");
    }
}
