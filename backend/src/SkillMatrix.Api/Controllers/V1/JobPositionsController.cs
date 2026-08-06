using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Organization;
using SkillMatrix.Application.Features.JobPositions;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Job positions of a department.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/job-positions")]
public sealed class JobPositionsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public JobPositionsController(ISender sender) => this.sender = sender;

    /// <summary>Lists job positions, optionally restricted to one department.</summary>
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
        var query = new GetJobPositionsQuery(pageIndex, pageSize, search, isActive, parentId, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one job position.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetJobPositionByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a job position.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateJobPositionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateJobPositionCommand(
            request.DepartmentId, request.Code, request.Name, request.Description);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a job position.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateJobPositionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateJobPositionCommand(
            id, request.DepartmentId, request.Code, request.Name, request.Description, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a job position. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateJobPositionCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated job position.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateJobPositionCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a job position that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteJobPositionCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
