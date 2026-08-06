using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Organization;
using SkillMatrix.Application.Features.ProductionLines;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Production lines of a department.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/production-lines")]
public sealed class ProductionLinesController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public ProductionLinesController(ISender sender) => this.sender = sender;

    /// <summary>Lists production lines, optionally restricted to one department.</summary>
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
        var query = new GetProductionLinesQuery(pageIndex, pageSize, search, isActive, parentId, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one production line.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetProductionLineByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a production line.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateProductionLineRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductionLineCommand(
            request.DepartmentId, request.Code, request.Name, request.Description);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a production line.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateProductionLineRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductionLineCommand(
            id, request.DepartmentId, request.Code, request.Name, request.Description, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a production line. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateProductionLineCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated production line.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateProductionLineCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a production line that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteProductionLineCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
