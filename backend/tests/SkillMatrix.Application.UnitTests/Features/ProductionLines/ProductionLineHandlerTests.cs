using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.ProductionLines;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.ProductionLines;

/// <summary>Covers production line creation and update: code uniqueness scoped to the department.</summary>
public sealed class ProductionLineHandlerTests
{
    private readonly IProductionLineRepository productionLines = Substitute.For<IProductionLineRepository>();
    private readonly IDepartmentRepository departments = Substitute.For<IDepartmentRepository>();
    private readonly Guid departmentId = Guid.CreateVersion7();

    [Fact]
    public async Task Create_rejects_a_code_already_used_within_the_same_department()
    {
        productionLines.CodeExistsAsync("PL-01", departmentId, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateProductionLineHandler(productionLines);

        await Should.ThrowAsync<ConflictException>(async () =>
            await handler.Handle(new CreateProductionLineCommand(departmentId, "PL-01", "Line 1", null), CancellationToken.None));

        productionLines.DidNotReceive().Add(Arg.Any<ProductionLine>());
    }

    [Fact]
    public async Task CreateValidation_rejects_a_department_that_does_not_exist()
    {
        departments.ExistsAsync(departmentId, Arg.Any<CancellationToken>()).Returns(false);
        var validation = new CreateProductionLineValidation(departments);

        var result = await validation.ValidateAsync(
            new CreateProductionLineCommand(departmentId, "PL-01", "Line 1", null),
            TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateProductionLineCommand.DepartmentId)
            && failure.ErrorMessage == "validation.productionLine.departmentId.notFound");
    }

    [Fact]
    public async Task Update_allows_keeping_its_own_code()
    {
        var line = new ProductionLine { DepartmentId = departmentId, Code = "PL-01", Name = "Line 1" };
        productionLines.GetByIdAsync(line.Id, Arg.Any<CancellationToken>()).Returns(line);
        productionLines.CodeExistsAsync("PL-01", departmentId, line.Id, Arg.Any<CancellationToken>()).Returns(false);

        var handler = new UpdateProductionLineHandler(productionLines);
        var command = new UpdateProductionLineCommand(line.Id, departmentId, "PL-01", "Line 1 Renamed", null, line.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Name.ShouldBe("Line 1 Renamed");
    }
}
