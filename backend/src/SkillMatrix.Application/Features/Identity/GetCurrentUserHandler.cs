using Mediator;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Application.Features.Identity;

/// <summary>Resolves the caller of the current request from the current-user abstraction.</summary>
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
            currentUser.Department,
            currentUser.EmployeeId,
            currentUser.Scopes.ToList(),
            IsSimulated: true));
}
