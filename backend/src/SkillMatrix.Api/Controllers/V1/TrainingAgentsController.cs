using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.TrainingAgents;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Whoever delivers training.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/training-agents")]
public sealed class TrainingAgentsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public TrainingAgentsController(ISender sender) => this.sender = sender;

    /// <summary>Lists training agents.</summary>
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
        var query = new GetTrainingAgentsQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one training agent.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetTrainingAgentByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Registers a training agent.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateTrainingAgentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateTrainingAgentCommand(
            request.Kind,
            request.EmployeeId,
            request.LegalName,
            request.Rfc,
            request.StpsRegistrationNumber,
            request.RegistrationValidUntil);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a training agent.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateTrainingAgentRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTrainingAgentCommand(
            id,
            request.Kind,
            request.EmployeeId,
            request.LegalName,
            request.Rfc,
            request.StpsRegistrationNumber,
            request.RegistrationValidUntil,
            request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a training agent. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateTrainingAgentCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated training agent.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateTrainingAgentCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a training agent that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteTrainingAgentCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
