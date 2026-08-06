using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Organization;
using SkillMatrix.Application.Features.Plants;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Work centres — the root of the organizational structure.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/plants")]
public sealed class PlantsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public PlantsController(ISender sender) => this.sender = sender;

    /// <summary>Lists work centres.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPlantsQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one work centre.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPlantByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reports the legal obligation set currently applicable to a work centre.</summary>
    [HttpGet("{id:guid}/obligations")]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> GetObligationsAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetPlantObligationsQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a work centre.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreatePlantRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreatePlantCommand(
            request.Code, request.Name, request.LegalName, request.Rfc, request.Address, request.TimeZoneId);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a work centre.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdatePlantRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdatePlantCommand(
            id,
            request.Code,
            request.Name,
            request.LegalName,
            request.Rfc,
            request.Address,
            request.TimeZoneId,
            request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a work centre. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivatePlantCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated work centre.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivatePlantCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
