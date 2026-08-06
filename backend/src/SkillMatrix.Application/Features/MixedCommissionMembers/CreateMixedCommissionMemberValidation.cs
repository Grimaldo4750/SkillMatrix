using FluentValidation;
using SkillMatrix.Application.Common.Responses;
using SkillMatrix.Domain.Repositories.Compliance;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Validates the structure of a <see cref="CreateMixedCommissionMemberCommand" />.</summary>
public sealed class CreateMixedCommissionMemberValidation : AbstractValidator<CreateMixedCommissionMemberCommand>
{
    /// <summary>Creates the structural rules for a new mixed commission member.</summary>
    /// <param name="mixedCommissions">Used to confirm the referenced commission exists.</param>
    /// <param name="employees">Used to confirm the referenced employee exists.</param>
    public CreateMixedCommissionMemberValidation(IMixedCommissionRepository mixedCommissions, IEmployeeRepository employees)
    {
        RuleFor(command => command.MixedCommissionId)
            .NotEmpty().WithMessage("validation.mixedCommissionMember.mixedCommissionId.required")
            .MustAsync((id, cancellationToken) => mixedCommissions.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.mixedCommissionMember.mixedCommissionId.notFound");

        RuleFor(command => command.EmployeeId)
            .NotEmpty().WithMessage("validation.mixedCommissionMember.employeeId.required")
            .MustAsync((id, cancellationToken) => employees.ExistsAsync(id, cancellationToken))
            .WithMessage("validation.mixedCommissionMember.employeeId.notFound");

        RuleFor(command => command.RepresentedSide)
            .Must(RepresentedSides.IsKnown)
            .WithMessage("validation.mixedCommissionMember.representedSide.unknown");

        RuleFor(command => command.Position)
            .Must(CommissionPositions.IsKnown)
            .WithMessage("validation.mixedCommissionMember.position.unknown");

        RuleFor(command => command.MemberFrom).NotEmpty()
            .WithMessage("validation.mixedCommissionMember.memberFrom.required");

        RuleFor(command => command.MemberTo)
            .Must((command, memberTo) => memberTo is null || memberTo >= command.MemberFrom)
            .WithMessage("validation.mixedCommissionMember.memberTo.beforeMemberFrom");
    }
}
