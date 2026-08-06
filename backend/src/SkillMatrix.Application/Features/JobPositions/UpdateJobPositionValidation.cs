using FluentValidation;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.JobPositions;

/// <summary>Validates the structure of an <see cref="UpdateJobPositionCommand" />.</summary>
public sealed class UpdateJobPositionValidation : AbstractValidator<UpdateJobPositionCommand>
{
    /// <summary>Creates the structural rules for replacing a job position.</summary>
    /// <param name="departments">Used to confirm the referenced department exists.</param>
    public UpdateJobPositionValidation(IDepartmentRepository departments)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.Code).NotEmpty().WithMessage("validation.jobPosition.code.required").MaximumLength(32).WithMessage("validation.jobPosition.code.maxLength");
        RuleFor(command => command.Name).NotEmpty().WithMessage("validation.jobPosition.name.required").MaximumLength(200).WithMessage("validation.jobPosition.name.maxLength");
        RuleFor(command => command.Description).MaximumLength(1000).WithMessage("validation.jobPosition.description.maxLength");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.DepartmentId)
            .NotEmpty().WithMessage("validation.jobPosition.departmentId.required")
            .MustAsync((departmentId, cancellationToken) => departments.ExistsAsync(departmentId, cancellationToken))
            .WithMessage("validation.jobPosition.departmentId.notFound");
    }
}
