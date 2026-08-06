using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>
/// Deactivates an official specific occupation, rejecting the request when it is already inactive or
/// when active courses still reference it.
/// </summary>
public sealed class DeactivateSpecificOccupationHandler : ICommandHandler<DeactivateSpecificOccupationCommand, SpecificOccupationResult>
{
    private readonly ISpecificOccupationRepository specificOccupations;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the specific occupation repository and the dependency guard.</summary>
    /// <param name="specificOccupations">Data access for the official specific-occupation catalog.</param>
    /// <param name="dependencyGuard">Resolves what actively references the specific occupation.</param>
    public DeactivateSpecificOccupationHandler(ISpecificOccupationRepository specificOccupations, IDependencyGuard dependencyGuard)
    {
        this.specificOccupations = specificOccupations;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<SpecificOccupationResult> Handle(
        DeactivateSpecificOccupationCommand command,
        CancellationToken cancellationToken)
    {
        var specificOccupation = await specificOccupations.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SpecificOccupation), command.Id);

        if (!specificOccupation.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyInactive");
        }

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<SpecificOccupation>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        specificOccupations.SetExpectedVersion(specificOccupation, command.RowVersion);
        specificOccupation.Deactivate();
        specificOccupations.Update(specificOccupation);

        return specificOccupation.Adapt<SpecificOccupationResult>();
    }
}
