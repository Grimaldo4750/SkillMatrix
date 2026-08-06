using SkillMatrix.Domain.Common;

namespace SkillMatrix.Domain.Entities.Organization;

/// <summary>A working schedule operated at a plant, against which coverage is measured.</summary>
public sealed class Shift : TenantEntity
{
    /// <summary>Identifier of the plant the shift is operated at.</summary>
    public required Guid PlantId { get; set; }

    /// <summary>Short code that identifies the shift, unique within its plant.</summary>
    public required string Code { get; set; }

    /// <summary>Common name of the shift.</summary>
    public required string Name { get; set; }

    /// <summary>Local clock time at which the shift starts.</summary>
    public required TimeOnly StartTime { get; set; }

    /// <summary>Local clock time at which the shift ends.</summary>
    public required TimeOnly EndTime { get; set; }

    /// <summary>
    /// Indicates that the shift ends on the day after it starts. Derived from the two times on
    /// write and stored so that coverage queries need not recompute it.
    /// </summary>
    public bool CrossesMidnight { get; private set; }

    /// <summary>The plant the shift is operated at.</summary>
    public Plant? Plant { get; set; }

    /// <summary>Recalculates whether the shift crosses midnight from its start and end times.</summary>
    public void RefreshMidnightCrossing() => CrossesMidnight = EndTime <= StartTime;
}
