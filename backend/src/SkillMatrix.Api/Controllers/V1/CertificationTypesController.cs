using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Competency;
using SkillMatrix.Application.Features.CertificationTypes;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Kinds of certification a worker can hold.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/certification-types")]
public sealed class CertificationTypesController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public CertificationTypesController(ISender sender) => this.sender = sender;

    /// <summary>Lists certification types.</summary>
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
        var query = new GetCertificationTypesQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one certification type.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetCertificationTypeByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a certification type.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateCertificationTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateCertificationTypeCommand(
            request.Code, request.Name, request.IssuerCategory, request.ValidityMonths, request.RequiresDocument);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a certification type.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateCertificationTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCertificationTypeCommand(
            id, request.Code, request.Name, request.IssuerCategory, request.ValidityMonths,
            request.RequiresDocument, request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a certification type. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateCertificationTypeCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated certification type.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateCertificationTypeCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a certification type that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.CompetencyWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteCertificationTypeCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
