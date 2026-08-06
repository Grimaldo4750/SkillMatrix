using FluentValidation;

namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>Validates the association request.</summary>
public sealed class LinkEmployeeIdentityValidation : AbstractValidator<LinkEmployeeIdentityCommand>
{
    /// <summary>Declares the rules an association request must satisfy.</summary>
    public LinkEmployeeIdentityValidation()
    {
        RuleFor(command => command.EmployeeId).NotEmpty().WithMessage("error.validation.required");
        RuleFor(command => command.UserId).NotEmpty().WithMessage("error.validation.required");
    }
}
