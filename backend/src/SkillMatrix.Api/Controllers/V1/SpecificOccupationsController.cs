using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Compliance;
using SkillMatrix.Application.Features.SpecificOccupations;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// The official labour-authority specific-occupation catalog. Seeded, never created through the API;
/// only the English label is ever writable.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/specific-occupations")]
public sealed class SpecificOccupationsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public SpecificOccupationsController(ISender sender) => this.sender = sender;

    /// <summary>Lists official specific occupations.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetSpecificOccupationsQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one official specific occupation.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSpecificOccupationByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Updates the English label of a specific occupation. Sending <c>officialCode</c> or
    /// <c>officialName</c> is refused with <c>Forbidden</c>.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateSpecificOccupationRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSpecificOccupationCommand(
            id, request.EnglishLabel, request.OfficialCode, request.OfficialName, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a specific occupation. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateSpecificOccupationCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated specific occupation.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateSpecificOccupationCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
