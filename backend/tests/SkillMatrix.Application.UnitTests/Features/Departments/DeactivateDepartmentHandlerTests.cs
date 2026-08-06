using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Departments;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Departments;

/// <summary>
/// Covers deactivation blocked by active dependents — here, production lines — and that the
/// blocking-reference payload names them rather than the deactivation cascading through.
/// </summary>
public sealed class DeactivateDepartmentHandlerTests
{
    private readonly IDepartmentRepository departments = Substitute.For<IDepartmentRepository>();
    private readonly IDependencyGuard dependencyGuard = Substitute.For<IDependencyGuard>();

    [Fact]
    public async Task Handle_rejects_deactivation_when_active_production_lines_reference_the_department()
    {
        var department = NewDepartment();
        departments.GetByIdAsync(department.Id, Arg.Any<CancellationToken>()).Returns(department);
        dependencyGuard.FindActiveReferencesAsync<Department>(department.Id, Arg.Any<CancellationToken>())
            .Returns([new BlockingReference("ProductionLine", 3), new BlockingReference("JobPosition", 1)]);

        var handler = new DeactivateDepartmentHandler(departments, dependencyGuard);
        var command = new DeactivateDepartmentCommand(department.Id, "Closing the department.", department.RowVersion);

        var exception = await Should.ThrowAsync<BusinessRuleViolationException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.catalog.hasActiveDependents");
        exception.BlockingReferences.ShouldNotBeNull();
        exception.BlockingReferences!.ShouldContain(reference => reference.EntityType == "ProductionLine" && reference.Count == 3);
        exception.BlockingReferences!.ShouldContain(reference => reference.EntityType == "JobPosition" && reference.Count == 1);
        departments.DidNotReceive().Update(Arg.Any<Department>());
    }

    [Fact]
    public async Task Handle_deactivates_a_department_free_of_dependents()
    {
        var department = NewDepartment();
        departments.GetByIdAsync(department.Id, Arg.Any<CancellationToken>()).Returns(department);
        dependencyGuard.FindActiveReferencesAsync<Department>(department.Id, Arg.Any<CancellationToken>())
            .Returns([]);

        var handler = new DeactivateDepartmentHandler(departments, dependencyGuard);
        var command = new DeactivateDepartmentCommand(department.Id, "Closing the department.", department.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.IsActive.ShouldBeFalse();
        departments.Received(1).Update(department);
    }

    private static Department NewDepartment() => new()
    {
        AreaId = Guid.CreateVersion7(),
        Code = "D-01",
        Name = "Assembly",
    };
}
