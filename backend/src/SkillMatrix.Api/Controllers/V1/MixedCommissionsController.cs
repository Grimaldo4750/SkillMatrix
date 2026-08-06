using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Compliance;
using SkillMatrix.Application.Features.MixedCommissions;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>The mixed training, instruction and productivity commission of a plant.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mixed-commissions")]
public sealed class MixedCommissionsController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public MixedCommissionsController(ISender sender) => this.sender = sender;

    /// <summary>Lists mixed commissions, optionally restricted to one plant.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.ComplianceRead)]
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
        var query = new GetMixedCommissionsQuery(pageIndex, pageSize, search, isActive, parentId, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one mixed commission.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMixedCommissionByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Constitutes a mixed commission for a plant.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateMixedCommissionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateMixedCommissionCommand(
            request.PlantId, request.EstablishedOn, request.RegistrationIdentifier, request.ValidFrom, request.ValidTo);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a mixed commission.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateMixedCommissionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMixedCommissionCommand(
            id, request.PlantId, request.EstablishedOn, request.RegistrationIdentifier,
            request.ValidFrom, request.ValidTo, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a mixed commission. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateMixedCommissionCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated mixed commission.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateMixedCommissionCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Transitions the commission from <c>Draft</c> to <c>Active</c>, enforcing the
    /// representation-parity and officer rules. Named distinctly from the record-level
    /// <c>activate</c> so the two are never confused.
    /// </summary>
    [HttpPost("{id:guid}/activate-commission")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> ActivateCommissionAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateCommissionStatusCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
