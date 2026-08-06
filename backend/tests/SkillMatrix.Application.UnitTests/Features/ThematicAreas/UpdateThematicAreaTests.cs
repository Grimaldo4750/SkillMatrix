using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.ThematicAreas;
using SkillMatrix.Domain.Entities.Compliance;
using SkillMatrix.Domain.Repositories.Compliance;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.ThematicAreas;

/// <summary>
/// Covers the immutability of the official thematic-area catalog: an attempt to write the
/// official code or Spanish wording is refused with <c>Forbidden</c>, and the Spanish text is
/// returned verbatim alongside the editable English label.
/// </summary>
public sealed class UpdateThematicAreaTests
{
    private readonly IThematicAreaRepository thematicAreas = Substitute.For<IThematicAreaRepository>();

    [Fact]
    public async Task Handle_rejects_an_attempt_to_write_the_official_name()
    {
        var handler = new UpdateThematicAreaHandler(thematicAreas);
        var command = new UpdateThematicAreaCommand(Guid.CreateVersion7(), "Safety", null, "Tampered wording", []);

        var exception = await Should.ThrowAsync<ForbiddenException>(
            async () => await handler.Handle(command, CancellationToken.None));

        exception.TranslationKey.ShouldBe("error.officialCatalog.officialFieldsAreImmutable");
        thematicAreas.DidNotReceive().Update(Arg.Any<ThematicArea>());
    }

    [Fact]
    public async Task Handle_rejects_an_attempt_to_write_the_official_code()
    {
        var handler = new UpdateThematicAreaHandler(thematicAreas);
        var command = new UpdateThematicAreaCommand(Guid.CreateVersion7(), "Safety", "99", null, []);

        await Should.ThrowAsync<ForbiddenException>(
            async () => await handler.Handle(command, CancellationToken.None));

        thematicAreas.DidNotReceive().Update(Arg.Any<ThematicArea>());
    }

    [Fact]
    public async Task Handle_updates_only_the_english_label_and_returns_the_official_text_verbatim()
    {
        var thematicArea = new ThematicArea
        {
            OfficialCode = "01",
            OfficialName = "Seguridad e Higiene",
            EnglishLabel = "Safety",
        };
        thematicAreas.GetByIdAsync(thematicArea.Id, Arg.Any<CancellationToken>()).Returns(thematicArea);

        var handler = new UpdateThematicAreaHandler(thematicAreas);
        var command = new UpdateThematicAreaCommand(thematicArea.Id, "Safety and Hygiene", null, null, thematicArea.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.EnglishLabel.ShouldBe("Safety and Hygiene");
        result.OfficialCode.ShouldBe("01");
        result.OfficialName.ShouldBe("Seguridad e Higiene");
    }
}
