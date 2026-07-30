namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// The caller of the current operation. Identity is owned by the identity provider, so this
/// abstraction is the only way the application learns who is acting, and nothing about the
/// caller is persisted as a user record.
/// </summary>
public interface ICurrentUser
{
    /// <summary>Identifier of the caller as issued by the identity provider.</summary>
    string UserId { get; }

    /// <summary>Name shown for the caller, as observed during this operation.</summary>
    string DisplayName { get; }

    /// <summary>Organizational unit reported for the caller.</summary>
    string Department { get; }

    /// <summary>Scopes the caller presented.</summary>
    IReadOnlyCollection<string> Scopes { get; }

    /// <summary>Indicates whether a caller identity was presented at all.</summary>
    bool IsAuthenticated { get; }
}
