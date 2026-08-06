namespace SkillMatrix.Api.Contracts.Compliance;

/// <summary>Body of a request to replace the writable fields of a mixed commission.</summary>
public sealed class UpdateMixedCommissionRequest
{
    /// <summary>Identifier of the work centre the commission serves.</summary>
    public required Guid PlantId { get; init; }

    /// <summary>Date the commission was constituted.</summary>
    public required DateOnly EstablishedOn { get; init; }

    /// <summary>Registration reference given by the labour authority, where one was issued.</summary>
    public string? RegistrationIdentifier { get; init; }

    /// <summary>First day of the validity period.</summary>
    public required DateOnly ValidFrom { get; init; }

    /// <summary>Last day of the validity period.</summary>
    public required DateOnly ValidTo { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
