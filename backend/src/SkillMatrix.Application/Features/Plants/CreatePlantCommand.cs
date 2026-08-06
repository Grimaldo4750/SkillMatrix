using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Creates a work centre.</summary>
/// <param name="Code">Short code, unique across all plants.</param>
/// <param name="Name">Common name of the plant.</param>
/// <param name="LegalName">Registered company name.</param>
/// <param name="Rfc">Federal taxpayer registry code of the operating legal entity.</param>
/// <param name="Address">Street address of the work centre.</param>
/// <param name="TimeZoneId">IANA time zone identifier used to render this plant's dates.</param>
public sealed record CreatePlantCommand(
    string Code,
    string Name,
    string LegalName,
    string Rfc,
    string Address,
    string TimeZoneId) : ICommand<PlantResult>, ITenantScopedRequest;
