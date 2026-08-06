using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>A member of a mixed commission, representing either the employer or the workers.</summary>
public sealed class MixedCommissionMember : TenantEntity
{
    /// <summary>Identifier of the commission served.</summary>
    public required Guid MixedCommissionId { get; set; }

    /// <summary>Identifier of the serving employee.</summary>
    public required Guid EmployeeId { get; set; }

    /// <summary>Which side the member represents.</summary>
    public required RepresentedSide RepresentedSide { get; set; }

    /// <summary>Office the member holds.</summary>
    public required CommissionPosition Position { get; set; }

    /// <summary>First day of membership.</summary>
    public required DateOnly MemberFrom { get; set; }

    /// <summary>Last day of membership, where it has ended.</summary>
    public DateOnly? MemberTo { get; set; }

    /// <summary>The commission served.</summary>
    public MixedCommission? MixedCommission { get; set; }

    /// <summary>The serving employee.</summary>
    public Employee? Employee { get; set; }
}
