using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.SpecificOccupations;

/// <summary>
/// Updates the English label of an official specific occupation, refusing any attempt to write the
/// official code or wording.
/// </summary>
public sealed class UpdateSpecificOccupationHandler : ICommandHandler<UpdateSpecificOccupationCommand, SpecificOccupationResult>
{
    private readonly ISpecificOccupationRepository specificOccupations;

    /// <summary>Creates the handler over the specific occupation repository.</summary>
    /// <param name="specificOccupations">Data access for the official specific-occupation catalog.</param>
    public UpdateSpecificOccupationHandler(ISpecificOccupationRepository specificOccupations) => this.specificOccupations = specificOccupations;

    /// <inheritdoc />
    public async ValueTask<SpecificOccupationResult> Handle(UpdateSpecificOccupationCommand command, CancellationToken cancellationToken)
    {
        if (command.OfficialCode is not null || command.OfficialName is not null)
        {
            throw new ForbiddenException("error.officialCatalog.officialFieldsAreImmutable");
        }

        var specificOccupation = await specificOccupations.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(SpecificOccupation), command.Id);

        specificOccupations.SetExpectedVersion(specificOccupation, command.RowVersion);
        specificOccupation.EnglishLabel = command.EnglishLabel;
        specificOccupations.Update(specificOccupation);

        return specificOccupation.Adapt<SpecificOccupationResult>();
    }
}
