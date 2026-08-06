using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Restores a deactivated production line, rejecting the request when its department is inactive.</summary>
public sealed class ActivateProductionLineHandler
    : ICommandHandler<ActivateProductionLineCommand, ProductionLineResult>
{
    private readonly IProductionLineRepository productionLines;
    private readonly IDepartmentRepository departments;

    /// <summary>Creates the handler over the production line and department repositories.</summary>
    /// <param name="productionLines">Data access for production lines.</param>
    /// <param name="departments">Data access for departments, used to check the parent's state.</param>
    public ActivateProductionLineHandler(IProductionLineRepository productionLines, IDepartmentRepository departments)
    {
        this.productionLines = productionLines;
        this.departments = departments;
    }

    /// <inheritdoc />
    public async ValueTask<ProductionLineResult> Handle(
        ActivateProductionLineCommand command,
        CancellationToken cancellationToken)
    {
        var line = await productionLines.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductionLine), command.Id);

        if (line.IsActive)
        {
            throw new ConflictException("error.catalog.recordAlreadyActive");
        }

        var department = await departments.GetByIdAsync(line.DepartmentId, cancellationToken);

        if (department is null || !department.IsActive)
        {
            throw new BusinessRuleViolationException("error.catalog.parentIsInactive");
        }

        productionLines.SetExpectedVersion(line, command.RowVersion);
        line.Activate();
        productionLines.Update(line);

        return line.Adapt<ProductionLineResult>();
    }
}
