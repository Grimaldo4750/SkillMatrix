using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Reads one production line by identifier.</summary>
public sealed class GetProductionLineByIdHandler : IQueryHandler<GetProductionLineByIdQuery, ProductionLineResult>
{
    private readonly IProductionLineRepository productionLines;

    /// <summary>Creates the handler over the production line repository.</summary>
    /// <param name="productionLines">Data access for production lines.</param>
    public GetProductionLineByIdHandler(IProductionLineRepository productionLines) =>
        this.productionLines = productionLines;

    /// <inheritdoc />
    public async ValueTask<ProductionLineResult> Handle(
        GetProductionLineByIdQuery query,
        CancellationToken cancellationToken)
    {
        var line = await productionLines.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductionLine), query.Id);

        return line.Adapt<ProductionLineResult>();
    }
}
