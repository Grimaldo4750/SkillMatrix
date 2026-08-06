using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.JobPositionRequirements;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>The requirement profile of a job position level, nested under the level it belongs to.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/job-position-levels/{levelId:guid}/requirements")]
public sealed class JobPositionRequirementsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public JobPositionRequirementsController(ISender sender) => this.sender = sender;

    /// <summary>Lists the requirement profile of a job position level.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> ListAsync(
        Guid levelId,
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetJobPositionRequirementsQuery(levelId, pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one job position requirement.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid levelId, Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetJobPositionRequirementByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Adds a required skill to the job position level.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        Guid levelId,
        [FromBody] CreateJobPositionRequirementRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateJobPositionRequirementCommand(
            levelId, request.SkillId, request.MinimumProficiency, request.IsMandatory);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a job position requirement.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid levelId,
        Guid id,
        [FromBody] UpdateJobPositionRequirementRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateJobPositionRequirementCommand(
            id, levelId, request.SkillId, request.MinimumProficiency, request.IsMandatory, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a job position requirement. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid levelId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateJobPositionRequirementCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated job position requirement.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid levelId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateJobPositionRequirementCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a job position requirement. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid levelId, Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteJobPositionRequirementCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
