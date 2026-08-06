using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>Creates a work centre, rejecting a code that is already in use.</summary>
public sealed class CreatePlantHandler : ICommandHandler<CreatePlantCommand, PlantResult>
{
    private readonly IPlantRepository plants;

    /// <summary>Creates the handler over the plant repository.</summary>
    /// <param name="plants">Data access for work centres.</param>
    public CreatePlantHandler(IPlantRepository plants) => this.plants = plants;

    /// <inheritdoc />
    public async ValueTask<PlantResult> Handle(CreatePlantCommand command, CancellationToken cancellationToken)
    {
        if (await plants.CodeExistsAsync(command.Code, scopeId: null, excludingId: null, cancellationToken))
        {
            throw new ConflictException("validation.plant.code.notUnique");
        }

        var plant = new Plant
        {
            Code = command.Code,
            Name = command.Name,
            LegalName = command.LegalName,
            Rfc = Rfc.CreateForLegalEntity(command.Rfc),
            Address = command.Address,
            TimeZoneId = command.TimeZoneId,
        };

        plants.Add(plant);

        return plant.Adapt<PlantResult>();
    }
}
