using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Domain.Entities.Competency;

/// <summary>
/// Whoever delivers training. An internal agent is an employee; an external agent must hold a
/// current labour-authority registration, and a lapsed registration bars it from new sessions
/// while leaving it attached to the certificates it already issued.
/// </summary>
public sealed class TrainingAgent : TenantEntity
{
    /// <summary>Whether the agent is internal to the company or contracted.</summary>
    public required TrainingAgentKind Kind { get; set; }

    /// <summary>Identifier of the delivering employee. Present only for an internal agent.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Registered name of the provider. Present only for an external agent.</summary>
    public string? LegalName { get; set; }

    /// <summary>Taxpayer registry code of the provider. Present only for an external agent.</summary>
    public Rfc? Rfc { get; set; }

    /// <summary>Labour-authority registration number. Present only for an external agent.</summary>
    public string? StpsRegistrationNumber { get; set; }

    /// <summary>Last day the registration is current. Present only for an external agent.</summary>
    public DateOnly? RegistrationValidUntil { get; set; }

    /// <summary>The delivering employee, for an internal agent.</summary>
    public Employee? Employee { get; set; }

    /// <summary>Indicates whether the agent may be named on a new course session.</summary>
    /// <param name="on">The date the session would take place.</param>
    /// <returns><see langword="true"/> when the agent is internal or its registration is current.</returns>
    public bool IsEligibleOn(DateOnly on) =>
        Kind == TrainingAgentKind.Internal || RegistrationValidUntil >= on;
}
