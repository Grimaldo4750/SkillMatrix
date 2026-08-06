namespace SkillMatrix.Api.Contracts.Organization;

/// <summary>Body of a request to replace the writable fields of a work centre.</summary>
public sealed class UpdatePlantRequest
{
    /// <summary>Short code, unique across all plants.</summary>
    public required string Code { get; init; }

    /// <summary>Common name of the plant.</summary>
    public required string Name { get; init; }

    /// <summary>Registered company name.</summary>
    public required string LegalName { get; init; }

    /// <summary>Federal taxpayer registry code of the operating legal entity.</summary>
    public required string Rfc { get; init; }

    /// <summary>Street address of the work centre.</summary>
    public required string Address { get; init; }

    /// <summary>IANA time zone identifier used to render this plant's dates.</summary>
    public required string TimeZoneId { get; init; }

    /// <summary>Concurrency token the caller read before this request.</summary>
    public required byte[] RowVersion { get; init; }
}
