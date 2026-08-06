using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Organization;
using SkillMatrix.Application.Features.Shifts;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Working schedules of a work centre.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/shifts")]
public sealed class ShiftsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public ShiftsController(ISender sender) => this.sender = sender;

    /// <summary>Lists shifts, optionally restricted to one plant.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] Guid? parentId = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetShiftsQuery(pageIndex, pageSize, search, isActive, parentId, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one shift.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetShiftByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a shift.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateShiftRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateShiftCommand(
            request.PlantId, request.Code, request.Name, request.StartTime, request.EndTime);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a shift.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateShiftRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateShiftCommand(
            id, request.PlantId, request.Code, request.Name, request.StartTime, request.EndTime, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a shift. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateShiftCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated shift.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateShiftCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a shift that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteShiftCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
