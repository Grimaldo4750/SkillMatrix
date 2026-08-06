using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Adds a member to a mixed commission.</summary>
/// <param name="MixedCommissionId">Identifier of the commission served.</param>
/// <param name="EmployeeId">Identifier of the serving employee.</param>
/// <param name="RepresentedSide">Which side the member represents.</param>
/// <param name="Position">Office the member holds.</param>
/// <param name="MemberFrom">First day of membership.</param>
/// <param name="MemberTo">Last day of membership, where it has already ended.</param>
public sealed record CreateMixedCommissionMemberCommand(
    Guid MixedCommissionId,
    Guid EmployeeId,
    string RepresentedSide,
    string Position,
    DateOnly MemberFrom,
    DateOnly? MemberTo) : ICommand<MixedCommissionMemberResult>, ITenantScopedRequest;
