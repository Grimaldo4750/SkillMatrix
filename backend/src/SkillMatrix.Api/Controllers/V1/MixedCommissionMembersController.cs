using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Compliance;
using SkillMatrix.Application.Features.MixedCommissionMembers;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Members of a mixed commission, nested under the commission they serve.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mixed-commissions/{commissionId:guid}/members")]
public sealed class MixedCommissionMembersController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public MixedCommissionMembersController(ISender sender) => this.sender = sender;

    /// <summary>Lists the members of a mixed commission.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> ListAsync(
        Guid commissionId,
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetMixedCommissionMembersQuery(
            commissionId, pageIndex, pageSize, search, isActive, sortBy, sortDescending);

        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one mixed commission member.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> GetByIdAsync(Guid commissionId, Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetMixedCommissionMemberByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Adds a member to the commission.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> CreateAsync(
        Guid commissionId,
        [FromBody] CreateMixedCommissionMemberRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateMixedCommissionMemberCommand(
            commissionId, request.EmployeeId, request.RepresentedSide, request.Position, request.MemberFrom, request.MemberTo);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a mixed commission member.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid commissionId,
        Guid id,
        [FromBody] UpdateMixedCommissionMemberRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMixedCommissionMemberCommand(
            id, commissionId, request.EmployeeId, request.RepresentedSide, request.Position,
            request.MemberFrom, request.MemberTo, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a mixed commission member. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid commissionId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateMixedCommissionMemberCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated mixed commission member.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid commissionId,
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateMixedCommissionMemberCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }
}
