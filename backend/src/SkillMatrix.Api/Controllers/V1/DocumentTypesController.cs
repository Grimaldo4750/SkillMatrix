using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.Compliance;
using SkillMatrix.Application.Features.DocumentTypes;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>Classifications of evidence documents.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/document-types")]
public sealed class DocumentTypesController : ApiControllerBase
{
    private readonly ISender sender;

    /// <summary>Creates the controller over the mediator.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    public DocumentTypesController(ISender sender) => this.sender = sender;

    /// <summary>Lists document types.</summary>
    [HttpGet]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetDocumentTypesQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one document type.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceRead)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetDocumentTypeByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Creates a document type.</summary>
    [HttpPost]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateDocumentTypeCommand(request.Code, request.Name, request.IsLegallyRequired);
        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>Replaces the writable fields of a document type.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateDocumentTypeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateDocumentTypeCommand(id, request.Code, request.Name, request.IsLegallyRequired, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates a document type. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateDocumentTypeCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated document type.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateDocumentTypeCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Removes a document type that nothing references. The row version travels in <c>If-Match</c>.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Capabilities.ComplianceWrite)]
    public async Task<IActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var rowVersion = IfMatchRowVersion.Require(Request);
        await sender.Send(new DeleteDocumentTypeCommand(id, rowVersion), cancellationToken);

        return NoContentResponse();
    }
}
