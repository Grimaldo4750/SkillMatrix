using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.TrainingAgents;

/// <summary>Validates the structure of an <see cref="UpdateTrainingAgentCommand" />, per the internal/external field rules.</summary>
public sealed class UpdateTrainingAgentValidation : AbstractValidator<UpdateTrainingAgentCommand>
{
    /// <summary>Creates the structural rules for replacing a training agent.</summary>
    /// <param name="employees">Used to confirm the referenced employee exists, for an internal agent.</param>
    public UpdateTrainingAgentValidation(IEmployeeRepository employees)
    {
        RuleFor(command => command.Id).NotEmpty().WithMessage("validation.catalog.id.required");
        RuleFor(command => command.RowVersion).NotEmpty().WithMessage("validation.catalog.rowVersion.required");

        RuleFor(command => command.Kind)
            .Must(TrainingAgentKinds.IsKnown)
            .WithMessage("validation.trainingAgent.kind.unknown");

        When(command => TrainingAgentKinds.IsKnown(command.Kind) && TrainingAgentKinds.Parse(command.Kind) == TrainingAgentKind.Internal, () =>
        {
            RuleFor(command => command.EmployeeId)
                .NotNull()
                .WithMessage("validation.trainingAgent.employeeId.requiredWhenInternal");

            RuleFor(command => command.EmployeeId)
                .MustAsync((id, cancellationToken) => employees.ExistsAsync(id!.Value, cancellationToken))
                .When(command => command.EmployeeId is not null)
                .WithMessage("validation.trainingAgent.employeeId.notFound");

            RuleFor(command => command.LegalName).Null().WithMessage("validation.trainingAgent.legalName.forbiddenWhenInternal");
            RuleFor(command => command.Rfc).Null().WithMessage("validation.trainingAgent.rfc.forbiddenWhenInternal");
            RuleFor(command => command.StpsRegistrationNumber).Null()
                .WithMessage("validation.trainingAgent.stpsRegistrationNumber.forbiddenWhenInternal");
            RuleFor(command => command.RegistrationValidUntil).Null()
                .WithMessage("validation.trainingAgent.registrationValidUntil.forbiddenWhenInternal");
        });

        When(command => TrainingAgentKinds.IsKnown(command.Kind) && TrainingAgentKinds.Parse(command.Kind) == TrainingAgentKind.External, () =>
        {
            RuleFor(command => command.EmployeeId).Null().WithMessage("validation.trainingAgent.employeeId.forbiddenWhenExternal");

            RuleFor(command => command.LegalName).NotEmpty().WithMessage("validation.trainingAgent.legalName.requiredWhenExternal")
                .MaximumLength(200).WithMessage("validation.trainingAgent.legalName.maxLength");

            RuleFor(command => command.Rfc)
                .NotEmpty().WithMessage("validation.trainingAgent.rfc.requiredWhenExternal")
                .Must(value => Rfc.TryCreate(value, out var rfc) && rfc.IsLegalEntity)
                .WithMessage("validation.trainingAgent.rfc.requiredWhenExternal");

            RuleFor(command => command.StpsRegistrationNumber).NotEmpty().WithMessage("validation.trainingAgent.stpsRegistrationNumber.requiredWhenExternal")
                .MaximumLength(64).WithMessage("validation.trainingAgent.stpsRegistrationNumber.maxLength");

            RuleFor(command => command.RegistrationValidUntil).NotNull()
                .WithMessage("validation.trainingAgent.registrationValidUntil.requiredWhenExternal");
        });
    }
}
