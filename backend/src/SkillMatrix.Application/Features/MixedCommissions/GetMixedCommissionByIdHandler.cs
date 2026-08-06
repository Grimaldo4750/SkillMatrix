using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;

namespace SkillMatrix.Application.Features.MixedCommissions;

/// <summary>Reads one mixed commission by identifier.</summary>
public sealed class GetMixedCommissionByIdHandler : IQueryHandler<GetMixedCommissionByIdQuery, MixedCommissionResult>
{
    private readonly IMixedCommissionRepository mixedCommissions;

    /// <summary>Creates the handler over the mixed commission repository.</summary>
    /// <param name="mixedCommissions">Data access for mixed commissions.</param>
    public GetMixedCommissionByIdHandler(IMixedCommissionRepository mixedCommissions) => this.mixedCommissions = mixedCommissions;

    /// <inheritdoc />
    public async ValueTask<MixedCommissionResult> Handle(
        GetMixedCommissionByIdQuery query,
        CancellationToken cancellationToken)
    {
        var mixedCommission = await mixedCommissions.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(MixedCommission), query.Id);

        return mixedCommission.Adapt<MixedCommissionResult>();
    }
}
