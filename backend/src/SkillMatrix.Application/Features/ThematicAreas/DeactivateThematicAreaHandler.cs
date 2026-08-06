using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.ThematicAreas;

/// <summary>
/// Deactivates an official thematic area, rejecting the request when it is already inactive or
/// when active courses still reference it.
/// </summary>
public sealed class DeactivateThematicAreaHandler : ICommandHandler<DeactivateThematicAreaCommand, ThematicAreaResult>
{
    private readonly IThematicAreaRepository thematicAreas;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the thematic area repository and the dependency guard.</summary>
    /// <param name="thematicAreas">Data access for the official thematic-area catalog.</param>
    /// <param name="dependencyGuard">Resolves what actively references the thematic area.</param>
    public DeactivateThematicAreaHandler(IThematicAreaRepository thematicAreas, IDependencyGuard dependencyGuard)
    {
        this.thematicAreas = thematicAreas;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<ThematicAreaResult> Handle(
        DeactivateThematicAreaCommand command,
        CancellationToken cancellationToken)
    {
        var thematicArea = await thematicAreas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ThematicArea), command.Id);

        if (!thematicArea.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<ThematicArea>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        thematicAreas.SetExpectedVersion(thematicArea, command.RowVersion);
        thematicArea.Deactivate();
        thematicAreas.Update(thematicArea);

        return thematicArea.Adapt<ThematicAreaResult>();
    }
}
