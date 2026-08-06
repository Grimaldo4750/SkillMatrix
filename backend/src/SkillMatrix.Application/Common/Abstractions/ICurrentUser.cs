namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// The caller of the current operation, as the identity provider describes them. Identity is
/// owned by the provider, so this abstraction is the only way the application learns who is
/// acting, and nothing about the caller is persisted as a user record.
///
/// Everything here comes from the presented token. The caller's employee record deliberately
/// does not: it is data rather than identity, it may not exist at all, and resolving it costs a
/// database read that the great majority of requests never need.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Identifier of the caller as issued by the identity provider.</summary>
    string UserId { get; }

    /// <summary>Name shown for the caller, as the identity provider reports it.</summary>
    string DisplayName { get; }

    /// <summary>Electronic mail address the identity provider holds for the caller.</summary>
    string Email { get; }

    /// <summary>
    /// Organization the caller acts within, or <see langword="null" /> when none was resolved —
    /// which happens only for a global administrator who nominated no organization.
    /// </summary>
    Guid? TenantId { get; }

    /// <summary>
    /// Indicates whether the caller may act across organizations. It selects which organization
    /// a request runs in and never grants a capability of its own.
    /// </summary>
    bool IsGlobalAdministrator { get; }

    /// <summary>Capabilities the presented token grants, expanded by the provider from the caller's roles.</summary>
    IReadOnlyCollection<string> Capabilities { get; }

    /// <summary>Indicates whether a caller identity was presented at all.</summary>
    bool IsAuthenticated { get; }
}
