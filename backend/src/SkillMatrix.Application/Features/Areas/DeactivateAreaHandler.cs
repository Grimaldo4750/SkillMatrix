using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>
/// Deactivates an area, rejecting the request when it is already inactive or when active
/// departments still reference it.
/// </summary>
public sealed class DeactivateAreaHandler : ICommandHandler<DeactivateAreaCommand, AreaResult>
{
    private readonly IAreaRepository areas;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the area repository and the dependency guard.</summary>
    /// <param name="areas">Data access for areas.</param>
    /// <param name="dependencyGuard">Resolves what actively references the area.</param>
    public DeactivateAreaHandler(IAreaRepository areas, IDependencyGuard dependencyGuard)
    {
        this.areas = areas;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<AreaResult> Handle(DeactivateAreaCommand command, CancellationToken cancellationToken)
    {
        var area = await areas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Area), command.Id);

        if (!area.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Area>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        areas.SetExpectedVersion(area, command.RowVersion);
        area.Deactivate();
        areas.Update(area);

        return area.Adapt<AreaResult>();
    }
}
