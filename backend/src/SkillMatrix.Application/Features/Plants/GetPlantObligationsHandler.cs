using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories.Organization;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Application.Features.Plants;

/// <summary>
/// Resolves the legal obligation set that currently applies to a plant. The judgment is made at
/// query time against current headcount, not a value stored anywhere.
/// </summary>
public sealed class GetPlantObligationsHandler : IQueryHandler<GetPlantObligationsQuery, PlantObligationsResult>
{
    private readonly IPlantRepository plants;
    private readonly IEmployeeRepository employees;

    /// <summary>Creates the handler over the plant and employee repositories.</summary>
    /// <param name="plants">Data access for work centres.</param>
    /// <param name="employees">Data access for the workforce master.</param>
    public GetPlantObligationsHandler(IPlantRepository plants, IEmployeeRepository employees)
    {
        this.plants = plants;
        this.employees = employees;
    }

    /// <inheritdoc />
    public async ValueTask<PlantObligationsResult> Handle(
        GetPlantObligationsQuery query,
        CancellationToken cancellationToken)
    {
        if (!await plants.ExistsAsync(query.PlantId, cancellationToken))
        {
            throw new NotFoundException(nameof(Plant), query.PlantId);
        }

        var headcount = await employees.CountActiveByPlantAsync(query.PlantId, cancellationToken);

        var obligationSet = headcount switch
        {
            <= 15 => ObligationSet.Basic,
            <= 50 => ObligationSet.Intermediate,
            _ => ObligationSet.Full,
        };

        return new PlantObligationsResult(headcount, obligationSet == ObligationSet.Full, obligationSet.ToString());
    }
}
