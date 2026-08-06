using Mapster;
using Mediator;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;

namespace SkillMatrix.Application.Features.ProductionLines;

/// <summary>Creates a production line, rejecting a code already in use within the department.</summary>
public sealed class CreateProductionLineHandler : ICommandHandler<CreateProductionLineCommand, ProductionLineResult>
{
    private readonly IProductionLineRepository productionLines;

    /// <summary>Creates the handler over the production line repository.</summary>
    /// <param name="productionLines">Data access for production lines.</param>
    public CreateProductionLineHandler(IProductionLineRepository productionLines) =>
        this.productionLines = productionLines;

    /// <inheritdoc />
    public async ValueTask<ProductionLineResult> Handle(
        CreateProductionLineCommand command,
        CancellationToken cancellationToken)
    {
        if (await productionLines.CodeExistsAsync(command.Code, command.DepartmentId, null, cancellationToken))
        {
            throw new ConflictException("validation.productionLine.code.notUnique");
        }

        var line = new ProductionLine
        {
            DepartmentId = command.DepartmentId,
            Code = command.Code,
            Name = command.Name,
            Description = command.Description,
        };

        productionLines.Add(line);

        return line.Adapt<ProductionLineResult>();
    }
}
