namespace SkillMatrix.Application.Features.Identity;

/// <summary>The authenticated caller, as the identity provider describes them.</summary>
/// <param name="UserId">Identifier of the caller at the identity provider.</param>
/// <param name="DisplayName">Name the identity provider holds for the caller.</param>
/// <param name="Email">Electronic mail address the identity provider holds for the caller.</param>
/// <param name="TenantId">
/// Organization the caller acts within, or <see langword="null" /> for a global administrator
/// who nominated none.
/// </param>
/// <param name="EmployeeId">
/// Employee record the caller's account is linked to, or <see langword="null" /> when no link
/// exists. An absent link is an ordinary state, not a failure.
/// </param>
/// <param name="Department">
/// Department of the linked employee, or <see langword="null" /> when no link exists.
/// </param>
/// <param name="Capabilities">Capabilities the presented token grants.</param>
/// <param name="IsGlobalAdministrator">Indicates whether the caller may act across organizations.</param>
public sealed record CurrentUserResult(
    string UserId,
    string DisplayName,
    string Email,
    Guid? TenantId,
    Guid? EmployeeId,
    string? Department,
    IReadOnlyList<string> Capabilities,
    bool IsGlobalAdministrator);
