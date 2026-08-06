using Mediator;

namespace SkillMatrix.Application.Features.Identity;

/// <summary>Asks for the caller of the current request, as resolved from its token.</summary>
public sealed record GetCurrentUserQuery : IQuery<CurrentUserResult>;
