using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Features.TrainingAgents;
using SkillMatrix.Domain.Repositories.Competency;
using SkillMatrix.Domain.Repositories.People;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.TrainingAgents;

/// <summary>
/// Covers training agent registration per FR-036: an external agent missing its STPS
/// registration is rejected; an internal agent missing its employee reference is rejected;
/// neither kind may carry the other kind's fields.
/// </summary>
public sealed class CreateTrainingAgentTests
{
    private readonly IEmployeeRepository employees = Substitute.For<IEmployeeRepository>();
    private readonly Guid employeeId = Guid.CreateVersion7();

    public CreateTrainingAgentTests() => employees.ExistsAsync(employeeId, Arg.Any<CancellationToken>()).Returns(true);

    [Fact]
    public async Task Validation_rejects_an_external_agent_missing_its_stps_registration()
    {
        var validation = new CreateTrainingAgentValidation(employees);
        var command = new CreateTrainingAgentCommand(
            "External", null, "Capacitación Externa S.A.", "CES010101AB1", null, new DateOnly(2027, 1, 1));

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateTrainingAgentCommand.StpsRegistrationNumber)
            && failure.ErrorMessage == "validation.trainingAgent.stpsRegistrationNumber.requiredWhenExternal");
    }

    [Fact]
    public async Task Validation_rejects_an_internal_agent_missing_its_employee()
    {
        var validation = new CreateTrainingAgentValidation(employees);
        var command = new CreateTrainingAgentCommand("Internal", null, null, null, null, null);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateTrainingAgentCommand.EmployeeId)
            && failure.ErrorMessage == "validation.trainingAgent.employeeId.requiredWhenInternal");
    }

    [Fact]
    public async Task Validation_rejects_an_internal_agent_carrying_external_fields()
    {
        var validation = new CreateTrainingAgentValidation(employees);
        var command = new CreateTrainingAgentCommand("Internal", employeeId, "Should not be here", null, null, null);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeFalse();
        result.Errors.ShouldContain(failure =>
            failure.PropertyName == nameof(CreateTrainingAgentCommand.LegalName)
            && failure.ErrorMessage == "validation.trainingAgent.legalName.forbiddenWhenInternal");
    }

    [Fact]
    public async Task Validation_accepts_a_well_formed_internal_agent()
    {
        var validation = new CreateTrainingAgentValidation(employees);
        var command = new CreateTrainingAgentCommand("Internal", employeeId, null, null, null, null);

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Validation_accepts_a_well_formed_external_agent()
    {
        var validation = new CreateTrainingAgentValidation(employees);
        var command = new CreateTrainingAgentCommand(
            "External", null, "Capacitación Externa S.A.", "CES010101AB1", "DC5-001", new DateOnly(2027, 1, 1));

        var result = await validation.ValidateAsync(command, TestContext.Current.CancellationToken);

        result.IsValid.ShouldBeTrue();
    }

    [Fact]
    public async Task Handle_stages_a_new_internal_agent()
    {
        var handler = new CreateTrainingAgentHandler(Substitute.For<ITrainingAgentRepository>());
        var command = new CreateTrainingAgentCommand("Internal", employeeId, null, null, null, null);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Kind.ShouldBe("Internal");
        result.EmployeeId.ShouldBe(employeeId);
        result.Rfc.ShouldBeNull();
    }
}
