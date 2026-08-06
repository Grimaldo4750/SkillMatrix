using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.Plants;
using SkillMatrix.Domain.Entities.Organization;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Plants;

/// <summary>Covers plant creation: code uniqueness and the shape of the returned result.</summary>
public sealed class CreatePlantHandlerTests
{
    private readonly IPlantRepository plants = Substitute.For<IPlantRepository>();

    [Fact]
    public async Task Handle_rejects_a_code_already_in_use()
    {
        plants.CodeExistsAsync("PLT-001", null, null, Arg.Any<CancellationToken>()).Returns(true);

        var handler = new CreatePlantHandler(plants);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCommand(), CancellationToken.None));

        plants.DidNotReceive().Add(Arg.Any<Plant>());
    }

    [Fact]
    public async Task Handle_stages_a_new_plant_and_returns_it_mapped()
    {
        plants.CodeExistsAsync("PLT-001", null, null, Arg.Any<CancellationToken>()).Returns(false);

        var handler = new CreatePlantHandler(plants);

        var result = await handler.Handle(ValidCommand(), CancellationToken.None);

        plants.Received(1).Add(Arg.Any<Plant>());
        result.Code.ShouldBe("PLT-001");
        result.Name.ShouldBe("Juárez Plant 1");
        result.Rfc.ShouldBe("ABC010101AB1");
        result.IsActive.ShouldBeTrue();
    }

    private static CreatePlantCommand ValidCommand() => new(
        Code: "PLT-001",
        Name: "Juárez Plant 1",
        LegalName: "Componentes del Norte S.A. de C.V.",
        Rfc: "ABC010101AB1",
        Address: "Av. Tecnológico 1200, Ciudad Juárez, Chihuahua",
        TimeZoneId: "America/Mexico_City");
}
