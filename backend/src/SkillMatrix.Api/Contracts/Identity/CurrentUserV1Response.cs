using SkillMatrix.Application.Features.Identity;

namespace SkillMatrix.Api.Contracts.Identity;

/// <summary>
/// The caller profile as version 1 published it. Its field set is frozen: a consumer written
/// against version 1 keeps working unchanged after identity moved to the provider, so no field
/// is removed and no type is narrowed here.
/// </summary>
/// <param name="UserId">Identifier of the caller.</param>
/// <param name="DisplayName">Name shown for the caller.</param>
/// <param name="Department">
/// Department of the linked employee, or the empty string when the account is linked to none —
/// which is the value version 1 already produced for a caller whose department was unknown.
/// </param>
/// <param name="EmployeeId">Employee the caller's account is linked to, or null when none is.</param>
/// <param name="Scopes">Capabilities the caller was granted.</param>
/// <param name="IsSimulated">
/// Always false. The field is retained because removing a published field breaks the version;
/// reporting false is how version 1 says the real identity provider is in place.
/// </param>
public sealed record CurrentUserV1Response(
    string UserId,
    string DisplayName,
    string Department,
    Guid? EmployeeId,
    IReadOnlyList<string> Scopes,
    bool IsSimulated)
{
    /// <summary>Narrows the resolved caller to the field set version 1 published.</summary>
    /// <param name="result">The resolved caller.</param>
    /// <returns>The version 1 shape.</returns>
    public static CurrentUserV1Response From(CurrentUserResult result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return new CurrentUserV1Response(
            result.UserId,
            result.DisplayName,
            result.Department ?? string.Empty,
            result.EmployeeId,
            result.Capabilities,
            IsSimulated: false);
    }
}
