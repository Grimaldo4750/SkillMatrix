using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>Restores a deactivated official specific occupation. A specific occupation has no parent, so there is no parent-inactive rule to check.</summary>
public sealed class ActivateSpecificOccupationHandler : ICommandHandler<ActivateSpecificOccupationCommand, SpecificOccupationResult>
{
    private readonly ISpecificOccupationRepository specificOccupations;

    /// <summary>Creates the handler over the specific occupation repository.</summary>
    /// <param name="specificOccupations">Data access for the official specific-occupation catalog.</param>
    public ActivateSpecificOccupationHandler(ISpecificOccupationRepository specificOccupations) => this.specificOccupations = specificOccupations;

    /// <inheritdoc />
    public async ValueTask<SpecificOccupationResult> Handle(ActivateSpecificOccupationCommand command, CancellationToken cancellationToken)
    {
        var specificOccupation = await specificOccupations.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SpecificOccupation), command.Id);

        if (specificOccupation.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        specificOccupations.SetExpectedVersion(specificOccupation, command.RowVersion);
        specificOccupation.Activate();
        specificOccupations.Update(specificOccupation);

        return specificOccupation.Adapt<SpecificOccupationResult>();
    }
}
