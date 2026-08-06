using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>Replaces the writable fields of a mixed commission member.</summary>
/// <param name="Id">Identifier of the membership.</param>
/// <param name="MixedCommissionId">Identifier of the commission served.</param>
/// <param name="EmployeeId">Identifier of the serving employee.</param>
/// <param name="RepresentedSide">Which side the member represents.</param>
/// <param name="Position">Office the member holds.</param>
/// <param name="MemberFrom">First day of membership.</param>
/// <param name="MemberTo">Last day of membership, where it has ended.</param>
/// <param name="RowVersion">Concurrency token the caller read before this request.</param>
public sealed record UpdateMixedCommissionMemberCommand(
    Guid Id,
    Guid MixedCommissionId,
    Guid EmployeeId,
    string RepresentedSide,
    string Position,
    DateOnly MemberFrom,
    DateOnly? MemberTo,
    byte[] RowVersion) : ICommand<MixedCommissionMemberResult>, ITenantScopedRequest;
