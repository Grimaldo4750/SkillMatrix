using Mediator;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Removes a production line, rejecting the request when any record still references it.</summary>
public sealed class DeleteProductionLineHandler : ICommandHandler<DeleteProductionLineCommand, Unit>
{
    private readonly IProductionLineRepository productionLines;
    private readonly IDependencyGuard dependencyGuard;

    /// <summary>Creates the handler over the production line repository and the dependency guard.</summary>
    /// <param name="productionLines">Data access for production lines.</param>
    /// <param name="dependencyGuard">Resolves what actively references the line.</param>
    public DeleteProductionLineHandler(IProductionLineRepository productionLines, IDependencyGuard dependencyGuard)
    {
        this.productionLines = productionLines;
        this.dependencyGuard = dependencyGuard;
    }

    /// <inheritdoc />
    public async ValueTask<Unit> Handle(DeleteProductionLineCommand command, CancellationToken cancellationToken)
    {
        var line = await productionLines.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductionLine), command.Id);

        var blockingReferences = await dependencyGuard.FindActiveReferencesAsync<ProductionLine>(
            command.Id, cancellationToken);

        if (blockingReferences.Count > 0)
        {
            throw new BusinessRuleViolationException("error.catalog.hasActiveDependents", blockingReferences);
        }

        productionLines.SetExpectedVersion(line, command.RowVersion);
        productionLines.Remove(line);

        return Unit.Value;
    }
}
