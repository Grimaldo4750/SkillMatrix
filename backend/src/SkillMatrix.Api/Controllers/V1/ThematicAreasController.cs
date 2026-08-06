using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Compliance;
using SkillMatrix.Application.Features.ThematicAreas;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>
/// The official labour-authority thematic-area catalog. Seeded, never created through the API;
/// only the English label is ever writable.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/thematic-areas")]
public sealed class ThematicAreasController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public ThematicAreasController(ISender sender) => this.sender = sender;

    /// <summary>Lists official thematic areas.</summary>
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
        var query = new GetThematicAreasQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one official thematic area.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetThematicAreaByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Updates the English label of a thematic area. Sending <c>officialCode</c> or
    /// <c>officialName</c> is refused with <c>Forbidden</c>.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateThematicAreaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateThematicAreaCommand(
            id, request.EnglishLabel, request.OfficialCode, request.OfficialName, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a thematic area. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateThematicAreaCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated thematic area.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateThematicAreaCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
