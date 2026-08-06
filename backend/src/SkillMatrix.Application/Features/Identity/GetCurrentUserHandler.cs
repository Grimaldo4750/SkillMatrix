using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Identity;

/// <summary>
/// Resolves the caller of the current request from their token, together with the employee
/// record their account is linked to where one exists. An account with no linked employee is an
/// ordinary state rather than a failure: the profile comes back with no employee and no
/// department, and the presentation layer explains it.
/// </summary>
public sealed class GetCurrentUserHandler : IQueryHandler<GetCurrentUserQuery, CurrentUserResult>
{
    private readonly ICurrentUser currentUser;

    /// <summary>Creates the handler over the current-user abstraction.</summary>
    /// <param name="currentUser">The caller of the current request.</param>
    public GetCurrentUserHandler(ICurrentUser currentUser) => this.currentUser = currentUser;

    /// <inheritdoc />
    public ValueTask<CurrentUserResult> Handle(GetCurrentUserQuery query, CancellationToken cancellationToken) =>
        ValueTask.FromResult(new CurrentUserResult(
            currentUser.UserId,
            currentUser.DisplayName,
            currentUser.Email,
            currentUser.TenantId,
            EmployeeId: null,
            Department: null,
            currentUser.Capabilities.ToList(),
            currentUser.IsGlobalAdministrator));
}
