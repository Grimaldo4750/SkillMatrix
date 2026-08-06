namespace SkillMatrix.Api.Authentication;

/// <summary>
/// The scope vocabulary an endpoint may require, per the identity contract. A role bundle in
/// the simulated identity configuration is nothing but a named set of these values, so adding a
/// scope here is what makes a new capability something a token can be granted.
/// </summary>
public static class Scopes
{
    /// <summary>Read one's own employee record and <c>/me</c>.</summary>
    public const string SelfRead = "self:read";

    /// <summary>Read organization catalogs.</summary>
    public const string OrganizationRead = "org:read";

    /// <summary>Create, update, deactivate, activate, and hard-delete organization catalogs.</summary>
    public const string OrganizationWrite = "org:write";

    /// <summary>Read any employee and their assignment history.</summary>
    public const string PeopleRead = "people:read";

    /// <summary>Create, update, deactivate, and activate employees.</summary>
    public const string PeopleWrite = "people:write";

    /// <summary>Read competency and training catalogs.</summary>
    public const string CompetencyRead = "competency:read";

    /// <summary>Write competency and training catalogs.</summary>
    public const string CompetencyWrite = "competency:write";

    /// <summary>Record skill evaluations. Reserved: no endpoint uses it in this feature.</summary>
    public const string EvaluationWrite = "evaluation:write";

    /// <summary>Read STPS compliance catalogs.</summary>
    public const string ComplianceRead = "compliance:read";

    /// <summary>Write STPS compliance catalogs.</summary>
    public const string ComplianceWrite = "compliance:write";

    /// <summary>Read risk configuration.</summary>
    public const string RiskRead = "risk:read";

    /// <summary>Write risk configuration.</summary>
    public const string RiskWrite = "risk:write";

    /// <summary>Read the audit trail. Reserved: no endpoint uses it in this feature.</summary>
    public const string AuditRead = "audit:read";

    /// <summary>
    /// Name of the combined authorization policy satisfied by either <see cref="PeopleRead" /> or
    /// <see cref="SelfRead" />. Not itself a scope a token carries — used only to authorize
    /// endpoints an Employee caller may reach for their own record, alongside Supervisor and
    /// above. The controller still narrows a <see cref="SelfRead" />-only caller to their own
    /// employee identifier.
    /// </summary>
    public const string PeopleReadOrSelf = "PeopleReadOrSelf";

    /// <summary>Every scope in the vocabulary, used to register one authorization policy each.</summary>
    public static readonly IReadOnlyList<string> All =
    [
        SelfRead,
        OrganizationRead,
        OrganizationWrite,
        PeopleRead,
        PeopleWrite,
        CompetencyRead,
        CompetencyWrite,
        EvaluationWrite,
        ComplianceRead,
        ComplianceWrite,
        RiskRead,
        RiskWrite,
        AuditRead,
    ];
}
