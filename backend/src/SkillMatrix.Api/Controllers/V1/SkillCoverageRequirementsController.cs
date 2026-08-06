using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.SkillCoverageRequirements;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Minimum staffing requirements of a skill, nested under the skill they constrain.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/skills/{skillId:guid}/coverage-requirements")]
public sealed class SkillCoverageRequirementsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public SkillCoverageRequirementsController(ISender sender) => this.sender = sender;

    /// <summary>Lists the coverage requirements of a skill.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> ListAsync(
        Guid skillId,
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetSkillCoverageRequirementsQuery(
            skillId, pageIndex, pageSize, search, isActive, sortBy, sortDescending);

        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one coverage requirement.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid skillId, Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetSkillCoverageRequirementByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Adds a coverage requirement to the skill.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        Guid skillId,
        [FromBody] CreateSkillCoverageRequirementRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateSkillCoverageRequirementCommand(
            skillId, request.ProductionLineId, request.ShiftId, request.MinimumProficiency, request.MinimumQualifiedHeadcount);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a coverage requirement.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid skillId,
        Guid id,
        [FromBody] UpdateSkillCoverageRequirementRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateSkillCoverageRequirementCommand(
            id,
            skillId,
            request.ProductionLineId,
            request.ShiftId,
            request.MinimumProficiency,
            request.MinimumQualifiedHeadcount,
            request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Deactivates a coverage requirement. The row is never removed. Rejected when this is the
    /// last active requirement of a critical skill.
    /// </summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid skillId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateSkillCoverageRequirementCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated coverage requirement.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid skillId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateSkillCoverageRequirementCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a coverage requirement. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid skillId, Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteSkillCoverageRequirementCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
