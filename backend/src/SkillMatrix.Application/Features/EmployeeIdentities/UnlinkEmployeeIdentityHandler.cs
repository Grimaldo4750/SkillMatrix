using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.EmployeeIdentities;

/// <summary>
/// Removes the association between a worker and an account.
///
/// The row is deleted rather than deactivated. An association is non-regulated bookkeeping with
/// nothing referencing it, which is the one case deletion is permitted — and retaining a
/// deactivated one would leave a departed person's account still resolving to a worker record,
/// which is the outcome removal exists to prevent.
/// </summary>
public sealed class UnlinkEmployeeIdentityHandler : ICommandHandler<UnlinkEmployeeIdentityCommand>
{
    private readonly IEmployeeIdentityRepository identities;

    /// <summary>Creates the handler over the associations.</summary>
    /// <param name="identities">Data access for the associations.</param>
    public UnlinkEmployeeIdentityHandler(IEmployeeIdentityRepository identities) => this.identities = identities;

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(
        UnlinkEmployeeIdentityCommand command,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);

        var identity = await identities.GetByEmployeeIdAsync(command.EmployeeId, cancellationToken)
            ?? throw new NotFoundException(nameof(EmployeeIdentity), command.EmployeeId);

        identities.Remove(identity);

        return Unit.Value;
    }
}
