using FluentValidation;

namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>Validates the removal request.</summary>
public sealed class UnlinkEmployeeIdentityValidation : AbstractValidator<UnlinkEmployeeIdentityCommand>
{
    /// <summary>Declares the rules a removal request must satisfy.</summary>
    public UnlinkEmployeeIdentityValidation()
    {
        RuleFor(command => command.EmployeeId).NotEmpty().WithMessage("error.validation.required");
    }
}
