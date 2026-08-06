namespace SkillMatrix.Api.Authentication;

/// <summary>
/// The permission vocabulary this API enforces. Each name is registered as an authorization
/// policy and is published in the capability catalog the identity provider imports, so a
/// capability exists here exactly when an endpoint requires it and an administrator can grant
/// it.
///
/// Names are lowercase and dot-separated, matching the convention the other applications
/// registered with the provider already use. They are a public contract: renaming one
/// invalidates every role assignment already made against it.
/// </summary>
public static class Capabilities
{
    /// <summary>Read one's own profile and one's own employee record.</summary>
    public const string SelfRead = "self.read";

    /// <summary>Read organization catalogs.</summary>
    public const string OrganizationRead = "org.read";

    /// <summary>Create, update, deactivate, activate, and delete organization catalogs.</summary>
    public const string OrganizationWrite = "org.write";

    /// <summary>Read any employee and their assignment history.</summary>
    public const string PeopleRead = "people.read";

    /// <summary>Create, update, deactivate, and activate employees, and link accounts to them.</summary>
    public const string PeopleWrite = "people.write";

    /// <summary>Read competency and training catalogs.</summary>
    public const string CompetencyRead = "competency.read";

    /// <summary>Write competency and training catalogs.</summary>
    public const string CompetencyWrite = "competency.write";

    /// <summary>Read compliance catalogs and records.</summary>
    public const string ComplianceRead = "compliance.read";

    /// <summary>Write compliance catalogs and records.</summary>
    public const string ComplianceWrite = "compliance.write";

    /// <summary>Read risk configuration.</summary>
    public const string RiskRead = "risk.read";

    /// <summary>Write risk configuration.</summary>
    public const string RiskWrite = "risk.write";

    /// <summary>
    /// Name of the combined authorization policy satisfied by either <see cref="PeopleRead" />
    /// or <see cref="SelfRead" />. It is a policy name and never a capability: it is not
    /// published, and no token ever carries it. The handler still narrows a
    /// <see cref="SelfRead" />-only caller to the employee their account is linked to.
    /// </summary>
    public const string PeopleReadOrSelf = "PeopleReadOrSelf";

    /// <summary>
    /// Every capability, in a fixed order. The order is part of the published catalog's
    /// stability: a repeated synchronization must never report an addition or a removal that
    /// did not happen.
    /// </summary>
    public static readonly IReadOnlyList<Capability> All =
    [
        new(SelfRead, "Read one's own profile and one's own employee record", "Self"),
        new(OrganizationRead, "Read plants, areas, departments, job positions, levels, shifts, and production lines", "Organization"),
        new(OrganizationWrite, "Create, update, deactivate, activate, and delete organization catalogs", "Organization"),
        new(PeopleRead, "Read any employee record and assignment history", "People"),
        new(PeopleWrite, "Create, update, deactivate, and activate employees, and link accounts to them", "People"),
        new(CompetencyRead, "Read skills, categories, courses, certification types, awareness topics, and requirements", "Competency"),
        new(CompetencyWrite, "Create, update, deactivate, activate, and delete competency and training catalogs", "Competency"),
        new(ComplianceRead, "Read compliance catalogs, mixed commissions, and document types", "Compliance"),
        new(ComplianceWrite, "Create, update, deactivate, activate, and delete compliance records", "Compliance"),
        new(RiskRead, "Read risk impact levels, probability levels, and thresholds", "Risk"),
        new(RiskWrite, "Create, update, deactivate, activate, and delete risk configuration", "Risk"),
    ];
}
