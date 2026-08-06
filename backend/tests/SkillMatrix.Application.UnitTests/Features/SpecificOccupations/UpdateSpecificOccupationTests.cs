using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.SpecificOccupations;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.SpecificOccupations;

/// <summary>
/// Covers the immutability of the official specific-occupation catalog: an attempt to write the
/// official code or Spanish wording is refused with <c>Forbidden</c>, and the Spanish text is
/// returned verbatim alongside the editable English label.
/// </summary>
public sealed class UpdateSpecificOccupationTests
{
    private readonly ISpecificOccupationRepository specificOccupations = Substitute.For<ISpecificOccupationRepository>();

    [Fact]
    public async Task Handle_rejects_an_attempt_to_write_the_official_name()
    {
        var handler = new UpdateSpecificOccupationHandler(specificOccupations);
        var command = new UpdateSpecificOccupationCommand(Guid.CreateVersion7(), "Machine Operator", null, "Tampered wording", []);

        var exception = await Should.ThrowAsync<ForbiddenException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.officialCatalog.officialFieldsAreImmutable");
        specificOccupations.DidNotReceive().Update(Arg.Any<SpecificOccupation>());
    }

    [Fact]
    public async Task Handle_rejects_an_attempt_to_write_the_official_code()
    {
        var handler = new UpdateSpecificOccupationHandler(specificOccupations);
        var command = new UpdateSpecificOccupationCommand(Guid.CreateVersion7(), "Machine Operator", "99", null, []);

        await Should.ThrowAsync<ForbiddenException>(
            async () => await handler.Handle(command, CancellationToken.None));

        specificOccupations.DidNotReceive().Update(Arg.Any<SpecificOccupation>());
    }

    [Fact]
    public async Task Handle_updates_only_the_english_label_and_returns_the_official_text_verbatim()
    {
        var specificOccupation = new SpecificOccupation
        {
            OfficialCode = "01",
            OfficialName = "Operador de Máquina",
            EnglishLabel = "Machine Operator",
        };
        specificOccupations.GetByIdAsync(specificOccupation.Id, Arg.Any<CancellationToken>()).Returns(specificOccupation);

        var handler = new UpdateSpecificOccupationHandler(specificOccupations);
        var command = new UpdateSpecificOccupationCommand(specificOccupation.Id, "Machine Operator", null, null, specificOccupation.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.EnglishLabel.ShouldBe("Machine Operator");
        result.OfficialCode.ShouldBe("01");
        result.OfficialName.ShouldBe("Operador de Máquina");
    }
}
