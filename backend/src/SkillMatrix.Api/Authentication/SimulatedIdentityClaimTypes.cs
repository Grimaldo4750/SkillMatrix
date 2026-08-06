namespace SkillMatrix.Api.Authentication;

/// <summary>The claim types the simulated authentication handler issues beyond the standard name identifier.</summary>
public static class SimulatedIdentityClaimTypes
{
    /// <summary>Carries the caller's mocked display name.</summary>
    public const string DisplayName = "display_name";

    /// <summary>Carries the caller's mocked department.</summary>
    public const string Department = "department";

    /// <summary>Carries the identifier of the employee record the token is linked to, when one is configured.</summary>
    public const string EmployeeId = "employee_id";

    /// <summary>Carries one granted scope. Repeated once per scope on the identity.</summary>
    public const string Scope = "scope";
}
