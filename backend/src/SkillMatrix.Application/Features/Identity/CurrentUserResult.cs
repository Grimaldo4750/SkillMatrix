namespace SkillMatrix.Application.Features.Identity;

/// <summary>The authenticated caller as resolved from the simulated identity token.</summary>
/// <param name="UserId">Identifier of the caller.</param>
/// <param name="DisplayName">Display name mocked for the caller.</param>
/// <param name="Department">Department mocked for the caller.</param>
/// <param name="EmployeeId">
/// Identifier of the employee record this caller represents, where the simulated identity
/// configuration links one; otherwise <see langword="null" />.
/// </param>
/// <param name="Scopes">Scopes granted to the caller.</param>
/// <param name="IsSimulated">
/// Always <see langword="true" /> while the identity scaffold is in place. Its removal is the
/// visible signal that the real identity provider has arrived.
/// </param>
public sealed record CurrentUserResult(
    string UserId,
    string DisplayName,
    string Department,
    Guid? EmployeeId,
    IReadOnlyList<string> Scopes,
    bool IsSimulated);
