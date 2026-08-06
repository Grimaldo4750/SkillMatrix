namespace SkillMatrix.Application.Features.MixedCommissionMembers;

/// <summary>A member of a mixed commission, as returned to a caller.</summary>
/// <param name="Id">Identifier of the membership.</param>
/// <param name="MixedCommissionId">Identifier of the commission served.</param>
/// <param name="EmployeeId">Identifier of the serving employee.</param>
/// <param name="RepresentedSide">Which side the member represents.</param>
/// <param name="Position">Office the member holds.</param>
/// <param name="MemberFrom">First day of membership.</param>
/// <param name="MemberTo">Last day of membership, where it has ended.</param>
/// <param name="IsActive">Whether the membership is currently active.</param>
/// <param name="CreatedOn">Instant the membership was created, in UTC.</param>
/// <param name="RowVersion">Concurrency token to supply on the next write.</param>
public sealed record MixedCommissionMemberResult(
    Guid Id,
    Guid MixedCommissionId,
    Guid EmployeeId,
    string RepresentedSide,
    string Position,
    DateOnly MemberFrom,
    DateOnly? MemberTo,
    bool IsActive,
    DateTimeOffset CreatedOn,
    byte[] RowVersion);
