using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.People;

/// <summary>
/// The association between one worker and one account at the identity provider.
///
/// A worker may exist with no account, and an account may exist with no worker — the two
/// describe different things and are created by different people at different times. Where both
/// describe the same person, this record relates them, and it is what lets a signed-in caller be
/// shown their own record.
///
/// It is keyed by the worker it belongs to, so a second association for the same worker cannot
/// be written at all. It carries no record of who created it: that is in the audit trail, with
/// every other mutation.
/// </summary>
public sealed class EmployeeIdentity : TenantEntity
{
    /// <summary>Identifier of the account at the identity provider, unique within the organization.</summary>
    public required Guid UserId { get; set; }

    /// <summary>The worker the account belongs to.</summary>
    public Employee? Employee { get; set; }

    /// <summary>
    /// Assigns the worker this association is keyed by. The identifier is the key rather than a
    /// separate column, which is what makes one association per worker a property of the schema
    /// instead of a rule a handler has to remember.
    /// </summary>
    /// <param name="employeeId">Identifier of the worker.</param>
    public void AssignEmployee(Guid employeeId) => Id = employeeId;
}
