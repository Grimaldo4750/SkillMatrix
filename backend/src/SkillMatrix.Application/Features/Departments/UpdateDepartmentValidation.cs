using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Departments;

/// <summary>Validates the structure of an <see cref="UpdateDepartmentCommand" />.</summary>
public sealed class UpdateDepartmentValidation : AbstractValidator<UpdateDepartmentCommand>
{
    /// <summary>Creates the structural rules for replacing a department.</summary>
    /// <param name="areas">Used to confirm the referenced area exists.</param>
    public UpdateDepartmentValidation(IAreaRepository areas)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.department.code.required").MaximumLength(32).WithMessage("validation.department.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.department.name.required").MaximumLength(200).WithMessage("validation.department.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.department.description.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.AreaId)
            .NotEmpty().WithMessage("validation.department.areaId.required")
            .MustAsync((areaId, cancellationToken) => areas.ExistsAsync(areaId, cancellationToken))
            .WithMessage("validation.department.areaId.notFound");
    }
}
