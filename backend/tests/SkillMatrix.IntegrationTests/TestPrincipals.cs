using System;
using System.Collections.Generic;

namespace SkillMatrix.IntegrationTests;

/// <summary>
/// The callers the suite presents. Each corresponds to a set of capabilities an administrator
/// would assign to a role at the identity provider, which is where the grouping now lives — the
/// API itself knows only capabilities.
/// </summary>
public static class TestPrincipals
{
    /// <summary>Organization every ordinary test caller belongs to.</summary>
    public static readonly Guid PrimaryTenantId = new("11111111-1111-1111-1111-111111111111");

    /// <summary>A second organization, used to prove records do not cross the partition.</summary>
    public static readonly Guid SecondaryTenantId = new("22222222-2222-2222-2222-222222222222");

    /// <summary>A caller who may read only their own record.</summary>
    public static readonly TestPrincipal Employee = new(
        "test-employee-token",
        "aaaaaaaa-0000-0000-0000-000000000001",
        "Test Employee",
        "employee@acme.test",
        PrimaryTenantId,
        IsGlobalAdministrator: false,
        ["self.read"]);

    /// <summary>A caller who may read across the catalogs but write nothing.</summary>
    public static readonly TestPrincipal Supervisor = new(
        "test-supervisor-token",
        "aaaaaaaa-0000-0000-0000-000000000002",
        "Test Supervisor",
        "supervisor@acme.test",
        PrimaryTenantId,
        IsGlobalAdministrator: false,
        ["self.read", "org.read", "people.read", "competency.read", "compliance.read", "risk.read"]);

    /// <summary>A caller who may administer people, competency, and compliance records.</summary>
    public static readonly TestPrincipal TrainingAdmin = new(
        "test-training-admin-token",
        "aaaaaaaa-0000-0000-0000-000000000003",
        "Test Training Administrator",
        "training.admin@acme.test",
        PrimaryTenantId,
        IsGlobalAdministrator: false,
        [
            "self.read", "org.read", "people.read", "people.write", "competency.read",
            "competency.write", "compliance.read", "compliance.write", "risk.read",
        ]);

    /// <summary>A caller holding every capability, within one organization.</summary>
    public static readonly TestPrincipal SystemAdmin = new(
        "test-system-admin-token",
        "aaaaaaaa-0000-0000-0000-000000000004",
        "Test System Administrator",
        "system.admin@acme.test",
        PrimaryTenantId,
        IsGlobalAdministrator: false,
        [
            "self.read", "org.read", "org.write", "people.read", "people.write",
            "competency.read", "competency.write", "compliance.read", "compliance.write",
            "risk.read", "risk.write",
        ]);

    /// <summary>A caller holding every capability who may also act across organizations.</summary>
    public static readonly TestPrincipal GlobalAdmin = new(
        "test-global-admin-token",
        "aaaaaaaa-0000-0000-0000-000000000005",
        "Test Global Administrator",
        "global.admin@acme.test",
        TenantId: null,
        IsGlobalAdministrator: true,
        [
            "self.read", "org.read", "org.write", "people.read", "people.write",
            "competency.read", "competency.write", "compliance.read", "compliance.write",
            "risk.read", "risk.write",
        ]);

    /// <summary>A caller in the second organization, holding every capability there.</summary>
    public static readonly TestPrincipal OtherTenantAdmin = new(
        "test-other-tenant-admin-token",
        "aaaaaaaa-0000-0000-0000-000000000006",
        "Other Organization Administrator",
        "admin@other.test",
        SecondaryTenantId,
        IsGlobalAdministrator: false,
        [
            "self.read", "org.read", "org.write", "people.read", "people.write",
            "competency.read", "competency.write", "compliance.read", "compliance.write",
            "risk.read", "risk.write",
        ]);

    /// <summary>Every caller the suite can present.</summary>
    public static readonly IReadOnlyList<TestPrincipal> All =
    [
        Employee,
        Supervisor,
        TrainingAdmin,
        SystemAdmin,
        GlobalAdmin,
        OtherTenantAdmin,
    ];
}
