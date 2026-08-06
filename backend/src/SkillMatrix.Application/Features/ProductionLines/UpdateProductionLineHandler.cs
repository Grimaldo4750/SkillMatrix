using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Replaces the writable fields of a production line, rejecting a code already in use.</summary>
public sealed class UpdateProductionLineHandler : ICommandHandler<UpdateProductionLineCommand, ProductionLineResult>
{
    private readonly IProductionLineRepository productionLines;

    /// <summary>Creates the handler over the production line repository.</summary>
    /// <param name="productionLines">Data access for production lines.</param>
    public UpdateProductionLineHandler(IProductionLineRepository productionLines) =>
        this.productionLines = productionLines;

    /// <inheritdoc />
    public async ValueTask<ProductionLineResult> Handle(
        UpdateProductionLineCommand command,
        CancellationToken cancellationToken)
    {
        var line = await productionLines.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductionLine), command.Id);

        if (await productionLines.CodeExistsAsync(command.Code, command.DepartmentId, command.Id, cancellationToken))
        {
            throw new ConflictException("validation.productionLine.code.notUnique");
        }

        productionLines.SetExpectedVersion(line, command.RowVersion);

        line.DepartmentId = command.DepartmentId;
        line.Code = command.Code;
        line.Name = command.Name;
        line.Description = command.Description;

        productionLines.Update(line);

        return line.Adapt<ProductionLineResult>();
    }
}
