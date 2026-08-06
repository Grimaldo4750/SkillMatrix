using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Common.Exceptions;
using SkillMatrix.Application.Features.SkillCategories;
using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.SkillCategories;

/// <summary>Covers skill category creation and update: code uniqueness is global, not scoped to any parent.</summary>
public sealed class SkillCategoryTests
{
    private readonly ISkillCategoryRepository categories = Substitute.For<ISkillCategoryRepository>();

    [Fact]
    public async Task Create_rejects_a_code_already_in_use()
    {
        categories.CodeExistsAsync("SC-01", null, null, Arg.Any<CancellationToken>()).Returns(true);
        var handler = new CreateSkillCategoryHandler(categories);

        await Should.ThrowAsync<ConflictException>(
            async () => await handler.Handle(ValidCreateCommand(), CancellationToken.None));

        categories.DidNotReceive().Add(Arg.Any<SkillCategory>());
    }

    [Fact]
    public async Task Create_stages_a_new_category_when_the_code_is_free()
    {
        categories.CodeExistsAsync("SC-01", null, null, Arg.Any<CancellationToken>()).Returns(false);
        var handler = new CreateSkillCategoryHandler(categories);

        var result = await handler.Handle(ValidCreateCommand(), CancellationToken.None);

        result.Code.ShouldBe("SC-01");
        categories.Received(1).Add(Arg.Any<SkillCategory>());
    }

    [Fact]
    public async Task Update_allows_keeping_the_same_code_by_excluding_itself()
    {
        var category = new SkillCategory { Code = "SC-01", Name = "Welding" };
        categories.GetByIdAsync(category.Id, Arg.Any<CancellationToken>()).Returns(category);
        categories.CodeExistsAsync("SC-01", null, category.Id, Arg.Any<CancellationToken>()).Returns(false);

        var handler = new UpdateSkillCategoryHandler(categories);
        var command = new UpdateSkillCategoryCommand(category.Id, "SC-01", "Welding Renamed", null, category.RowVersion);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Name.ShouldBe("Welding Renamed");
    }

    private static CreateSkillCategoryCommand ValidCreateCommand() => new("SC-01", "Welding", "Welding-related skills");
}
