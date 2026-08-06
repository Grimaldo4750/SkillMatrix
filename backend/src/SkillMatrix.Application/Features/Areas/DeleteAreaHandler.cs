using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.Areas;

/// <summary>Removes an area, rejecting the request when any record still references it.</summary>
public sealed class DeleteAreaHandler : ICommandHandler<DeleteAreaCommand, Unit>
{
    private readonly IAreaRepository areas;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the area repository and the dependency guard.</summary>
    /// <param name="areas">Data access for areas.</param>
    /// <param name="dependencyGuard">Resolves what actively references the area.</param>
    public DeleteAreaHandler(IAreaRepository areas, IDependencyGuard dependencyGuard)
    {
        this.areas = areas;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteAreaCommand command, CancellationToken cancellationToken)
    {
        var area = await areas.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Area), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<Area>(command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        areas.SetExpectedVersion(area, command.RowVersion);
        areas.Remove(area);

        return Unit.Value;
    }
}
