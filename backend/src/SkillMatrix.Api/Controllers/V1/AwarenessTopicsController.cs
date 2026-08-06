using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.AwarenessTopics;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Subjects every worker, or every worker in named job positions, must be made aware of.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/awareness-topics")]
public sealed class AwarenessTopicsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public AwarenessTopicsController(ISender sender) => this.sender = sender;

    /// <summary>Lists awareness topics.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAwarenessTopicsQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one awareness topic.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAwarenessTopicByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates an awareness topic.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateAwarenessTopicRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateAwarenessTopicCommand(
            request.Code, request.Name, request.Description, request.AppliesToAllEmployees, request.JobPositionIds);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of an awareness topic.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateAwarenessTopicRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateAwarenessTopicCommand(
            id, request.Code, request.Name, request.Description, request.AppliesToAllEmployees,
            request.JobPositionIds, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates an awareness topic. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateAwarenessTopicCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated awareness topic.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateAwarenessTopicCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes an awareness topic that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteAwarenessTopicCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
