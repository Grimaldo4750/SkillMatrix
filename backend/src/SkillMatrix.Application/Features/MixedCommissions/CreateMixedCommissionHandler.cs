using Mapster;
using Mediator;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>
/// Constitutes a mixed commission, deriving <c>isLegallyRequired</c> from the plant's active
/// headcount at the moment of constitution — a plant of 50 or fewer active
/// employees is accepted as voluntary rather than legally required.
/// </summary>
public sealed class CreateMixedCommissionHandler : ICommandHandler<CreateMixedCommissionCommand, MixedCommissionResult>
{
    private readonly IMixedCommissionRepository mixedCommissions;
    private readonly IEmployeeRepository employees;

    /// <summary>Creates the handler over the mixed commission and employee repositories.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    /// <param name="employees">Data access for the workforce master, used to resolve headcount.</param>
    public CreateMixedCommissionHandler(IMixedCommissionRepository mixedCommissions, IEmployeeRepository employees)
    {
        this.mixedCommissions = mixedCommissions;
        this.employees = employees;
    }

    /// <inheritdoc />
    public async ValueTask<MixedCommissionResult> Handle(
        CreateMixedCommissionCommand command,
        CancellationToken cancellationToken)
    {
        var headcount = await employees.CountActiveByPlantAsync(command.PlantId, cancellationToken);

        var mixedCommission = new MixedCommission
        {
            PlantId = command.PlantId,
            EstablishedOn = command.EstablishedOn,
            RegistrationIdentifier = command.RegistrationIdentifier,
            ValidFrom = command.ValidFrom,
            ValidTo = command.ValidTo,
            IsLegallyRequired = headcount > 50,
        };

        mixedCommissions.Add(mixedCommission);

        return mixedCommission.Adapt<MixedCommissionResult>();
    }
}
