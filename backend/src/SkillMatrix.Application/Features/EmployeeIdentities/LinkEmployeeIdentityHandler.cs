using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>
/// Associates a worker with an account at the identity provider.
///
/// Both uniqueness rules are also enforced by the schema — one by the primary key, one by a
/// unique index — so the checks here exist to answer with a conflict the caller can act on
/// rather than a database error. The schema remains the guarantee; this is the courtesy.
/// </summary>
public sealed class LinkEmployeeIdentityHandler : ICommandHandler<LinkEmployeeIdentityCommand, EmployeeIdentityResult>
{
    private readonly IEmployeeRepository employees;
    private readonly IEmployeeIdentityRepository identities;

    /// <summary>Creates the handler over the workforce master and the associations.</summary>
    /// <param name="employees">Data access for the workforce master.</param>
    /// <param name="identities">Data access for the associations.</param>
    public LinkEmployeeIdentityHandler(IEmployeeRepository employees, IEmployeeIdentityRepository identities)
    {
        this.employees = employees;
        this.identities = identities;
    }

    /// <inheritdoc />
    public async ValueTask<EmployeeIdentityResult> Handle(
        LinkEmployeeIdentityCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        // A worker of another organization is filtered out of this read entirely, so a
        // cross-organization attempt is answered as though the worker did not exist.
        if (!await employees.ExistsAsync(command.EmployeeId, cancellationToken))
        {
            throw new NotFoundException(nameof(Employee), command.EmployeeId);
        }

        if (await identities.GetByEmployeeIdAsync(command.EmployeeId, cancellationToken) is not null)
        {
            throw new ConflictException("error.employeeIdentity.employeeAlreadyLinked");
        }

        if (await identities.UserIsLinkedAsync(command.UserId, cancellationToken))
        {
            throw new ConflictException("error.employeeIdentity.userAlreadyLinked");
        }

        var identity = new EmployeeIdentity { UserId = command.UserId };
        identity.AssignEmployee(command.EmployeeId);

        identities.Add(identity);

        return new EmployeeIdentityResult(command.EmployeeId, command.UserId, identity.RowVersion);
    }
}
