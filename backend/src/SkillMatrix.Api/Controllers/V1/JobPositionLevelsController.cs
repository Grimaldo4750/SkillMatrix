using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Organization;
using SkillMatrix.Application.Features.JobPositionLevels;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Internal levels of a job position, nested under the job position they belong to.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/job-positions/{jobPositionId:guid}/levels")]
public sealed class JobPositionLevelsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public JobPositionLevelsController(ISender sender) => this.sender = sender;

    /// <summary>Lists the levels of a job position.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> ListAsync(
        Guid jobPositionId,
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetJobPositionLevelsQuery(
            jobPositionId, pageIndex, pageSize, search, isActive, sortBy, sortDescending);

        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one job position level.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationRead)]
    public async Task<IActionResult> GetByIdAsync(Guid jobPositionId, Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetJobPositionLevelByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Adds a level to the job position.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> CreateAsync(
        Guid jobPositionId,
        [FromBody] CreateJobPositionLevelRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateJobPositionLevelCommand(jobPositionId, request.Code, request.Name, request.Ordinal);
        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a job position level.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid jobPositionId,
        Guid id,
        [FromBody] UpdateJobPositionLevelRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateJobPositionLevelCommand(
            id, request.JobPositionId, request.Code, request.Name, request.Ordinal, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a job position level. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid jobPositionId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateJobPositionLevelCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated job position level.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid jobPositionId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateJobPositionLevelCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a level that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.OrganizationWrite)]
    public async Task<IActionResult> DeleteAsync(Guid jobPositionId, Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteJobPositionLevelCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
