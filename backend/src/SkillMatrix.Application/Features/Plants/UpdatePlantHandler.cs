using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Replaces the writable fields of a work centre, rejecting a code already in use.</summary>
public sealed class UpdatePlantHandler : ICommandHandler<UpdatePlantCommand, PlantResult>
{
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the plant repository.</summary>
    /// <param name="plants">Data access for work centres.</param>
    public UpdatePlantHandler(IPlantRepository plants) => this.plants = plants;

    /// <inheritdoc />
    public async ValueTask<PlantResult> Handle(UpdatePlantCommand command, CancellationToken cancellationToken)
    {
        var plant = await plants.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plant), command.Id);

        if (await plants.CodeExistsAsync(command.Code, scopeId: null, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.plant.code.notUnique");
        }

        plants.SetExpectedVersion(plant, command.RowVersion);

        plant.Code = command.Code;
        plant.Name = command.Name;
        plant.LegalName = command.LegalName;
        plant.Rfc = Rfc.CreateForLegalEntity(command.Rfc);
        plant.Address = command.Address;
        plant.TimeZoneId = command.TimeZoneId;

        plants.Update(plant);

        return plant.Adapt<PlantResult>();
    }
}
