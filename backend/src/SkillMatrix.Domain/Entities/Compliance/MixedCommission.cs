using SkillMatrix.Domain.Common;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;

namespace SkillMatrix.Domain.Entities.Compliance;

/// <summary>
/// The mixed training, instruction and productivity commission of a work centre. Whether the
/// commission is legally required is judged from headcount at the moment it is constituted and
/// stored, because the obligation attaches at that moment and does not follow later headcount.
/// </summary>
public sealed class MixedCommission : TenantEntity
{
    /// <summary>Identifier of the work centre the commission serves.</summary>
    public required Guid PlantId { get; set; }

    /// <summary>Date the commission was constituted.</summary>
    public required DateOnly EstablishedOn { get; set; }

    /// <summary>Registration reference given by the labour authority, where one was issued.</summary>
    public string? RegistrationIdentifier { get; set; }

    /// <summary>First day of the validity period.</summary>
    public required DateOnly ValidFrom { get; set; }

    /// <summary>Last day of the validity period.</summary>
    public required DateOnly ValidTo { get; set; }

    /// <summary>Lifecycle state of the commission.</summary>
    public MixedCommissionStatus Status { get; set; } = MixedCommissionStatus.Draft;

    /// <summary>Indicates that headcount obliged the work centre to constitute the commission.</summary>
    public bool IsLegallyRequired { get; set; }

    /// <summary>The work centre the commission serves.</summary>
    public Plant? Plant { get; set; }

    /// <summary>Members of the commission from both represented sides.</summary>
    public ICollection<MixedCommissionMember> Members { get; } = [];
}
