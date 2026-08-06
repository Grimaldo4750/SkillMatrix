using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Common.Behaviors;

/// <summary>
/// Narrows a caller who holds only the self-read capability to the employee record their account
/// is linked to. A caller holding the broad people-read capability passes without a lookup, so
/// the cost is paid only by the requests that need it.
///
/// A caller whose account is linked to no employee is refused every identifier, including their
/// own — there is no record that is theirs. That is a refusal rather than an error: it means
/// only that nothing here belongs to them.
/// </summary>
public sealed class SelfAccessNarrowing : ISelfAccessNarrowing
{
    /// <summary>Capability that grants any employee record, bypassing the narrowing.</summary>
    public const string PeopleReadCapability = "people.read";

    private readonly ICurrentUser currentUser;
    private readonly IEmployeeIdentityRepository identities;

    /// <summary>Creates the narrowing over the caller and the account associations.</summary>
    /// <param name="currentUser">The caller of the current operation.</param>
    /// <param name="identities">Data access for the association between workers and accounts.</param>
    public SelfAccessNarrowing(ICurrentUser currentUser, IEmployeeIdentityRepository identities)
    {
        this.currentUser = currentUser;
        this.identities = identities;
    }

    /// <inheritdoc />
    public async Task EnsureMayReadAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        if (currentUser.IsGlobalAdministrator || currentUser.Capabilities.Contains(PeopleReadCapability))
        {
            return;
        }

        if (!Guid.TryParse(currentUser.UserId, out var userId))
        {
            throw new ForbiddenException("error.identity.forbidden");
        }

        var ownEmployeeId = await identities.GetEmployeeIdForUserAsync(userId, cancellationToken);

        if (ownEmployeeId != employeeId)
        {
            throw new ForbiddenException("error.identity.forbidden");
        }
    }
}
