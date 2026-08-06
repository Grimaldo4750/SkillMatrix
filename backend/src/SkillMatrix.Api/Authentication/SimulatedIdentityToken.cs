namespace SkillMatrix.Api.Authentication;

/// <summary>One configured bearer token and the caller it resolves to when presented.</summary>
public sealed class SimulatedIdentityToken
{
    /// <summary>The opaque bearer value a caller presents. Unique among all configured tokens.</summary>
    public string Token { get; set; } = string.Empty;

    /// <summary>Identifier of the caller, in the shape the future identity provider would issue.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>Display name mocked for the caller.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>Department mocked for the caller.</summary>
    public string Department { get; set; } = string.Empty;

    /// <summary>
    /// Identifier of the employee record this token represents, where the caller should be able
    /// to read their own record under <c>self:read</c>. Absent when the token is not linked to
    /// any employee row.
    /// </summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Scopes granted to the caller.</summary>
    public IReadOnlyList<string> Scopes { get; set; } = [];
}
