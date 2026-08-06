namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to replace the writable fields of a shift.</summary>
public sealed class UpdateShiftRequest
{
    /// <summary>Identifier of the plant the shift is operated at.</summary>
    public required Guid PlantId { get; init; }

    /// <summary>Short code, unique within the plant.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the shift.</summary>
    public required string Name { get; init; }

    /// <summary>Local clock time at which the shift starts.</summary>
    public required TimeOnly StartTime { get; init; }

    /// <summary>Local clock time at which the shift ends.</summary>
    public required TimeOnly EndTime { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
