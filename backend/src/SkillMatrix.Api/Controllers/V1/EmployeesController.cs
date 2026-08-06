using Asp.Versioning;
using Mediator;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SkillMatrix.Api.Authentication;
using SkillMatrix.Api.Common;
using SkillMatrix.Api.Contracts;
using SkillMatrix.Api.Contracts.People;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Employees;

namespace SkillMatrix.Api.Controllers.V1;

/// <summary>The workforce master.</summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/employees")]
public sealed class EmployeesController : ApiControllerBase
{
    private readonly ISender sender;
    private readonly ICurrentUser currentUser;

    /// <summary>Creates the controller over the mediator and the caller's identity.</summary>
    /// <param name="sender">Dispatches commands and queries to their handlers.</param>
    /// <param name="currentUser">The caller, used to narrow a <c>self:read</c>-only request to their own record.</param>
    public EmployeesController(ISender sender, ICurrentUser currentUser)
    {
        this.sender = sender;
        this.currentUser = currentUser;
    }

    /// <summary>Lists employees.</summary>
    [HttpGet]
    [Authorize(Policy = Scopes.PeopleRead)]
    public async Task<IActionResult> ListAsync(
        [FromQuery] int pageIndex = 0,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var query = new GetEmployeesQuery(pageIndex, pageSize, search, isActive, sortBy, sortDescending);
        var result = await sender.Send(query, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Reads one employee. A caller holding only <c>self:read</c> may read solely their own record.</summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = Scopes.PeopleReadOrSelf)]
    public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        RequireOwnRecordUnlessPeopleRead(id);

        var result = await sender.Send(new GetEmployeeByIdQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Reads the assignment history of an employee, most recent first. A caller holding only
    /// <c>self:read</c> may read solely their own history.
    /// </summary>
    [HttpGet("{id:guid}/assignments")]
    [Authorize(Policy = Scopes.PeopleReadOrSelf)]
    public async Task<IActionResult> GetAssignmentsAsync(Guid id, CancellationToken cancellationToken)
    {
        RequireOwnRecordUnlessPeopleRead(id);

        var result = await sender.Send(new GetEmployeeAssignmentsQuery(id), cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Registers a worker and opens their first assignment.</summary>
    [HttpPost]
    [Authorize(Policy = Scopes.PeopleWrite)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateEmployeeCommand(
            request.EmployeeNumber,
            request.FirstName,
            request.PaternalSurname,
            request.MaternalSurname,
            request.Curp,
            request.Rfc,
            request.SocialSecurityNumber,
            request.BirthDate,
            request.HireDate,
            request.CorporateEmail,
            request.JobPositionLevelId,
            request.ProductionLineId,
            request.ShiftId);

        var result = await sender.Send(command, cancellationToken);

        return CreatedResponse(result);
    }

    /// <summary>
    /// Replaces the writable fields of an employee. A change to the job position level,
    /// production line, or shift closes the current assignment and opens a new one.
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = Scopes.PeopleWrite)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateEmployeeCommand(
            id,
            request.EmployeeNumber,
            request.FirstName,
            request.PaternalSurname,
            request.MaternalSurname,
            request.Curp,
            request.Rfc,
            request.SocialSecurityNumber,
            request.BirthDate,
            request.HireDate,
            request.CorporateEmail,
            request.JobPositionLevelId,
            request.ProductionLineId,
            request.ShiftId,
            request.AssignmentChangeReason,
            request.RowVersion);

        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Deactivates an employee. The row is never removed.</summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = Scopes.PeopleWrite)]
    public async Task<IActionResult> DeactivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new DeactivateEmployeeCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>Restores a deactivated employee.</summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = Scopes.PeopleWrite)]
    public async Task<IActionResult> ActivateAsync(
        Guid id,
        [FromBody] ReasonedRequest request,
        CancellationToken cancellationToken)
    {
        var command = new ActivateEmployeeCommand(id, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Ends the employment relationship: records the termination date, closes the open
    /// assignment, and deactivates the employee, all in one operation.
    /// </summary>
    [HttpPost("{id:guid}/terminate")]
    [Authorize(Policy = Scopes.PeopleWrite)]
    public async Task<IActionResult> TerminateAsync(
        Guid id,
        [FromBody] TerminateEmployeeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new TerminateEmployeeCommand(id, request.TerminationDate, request.Reason, request.RowVersion);
        var result = await sender.Send(command, cancellationToken);

        return SuccessResponse(result);
    }

    /// <summary>
    /// Refuses the request unless the caller holds <c>people:read</c> or the requested identifier
    /// is the employee record their token is linked to.
    /// </summary>
    private void RequireOwnRecordUnlessPeopleRead(Guid id)
    {
        if (currentUser.Scopes.Contains(Scopes.PeopleRead))
        {
            return;
        }

        if (currentUser.EmployeeId != id)
        {
            throw new ForbiddenException("error.identity.forbidden");
        }
    }
}
