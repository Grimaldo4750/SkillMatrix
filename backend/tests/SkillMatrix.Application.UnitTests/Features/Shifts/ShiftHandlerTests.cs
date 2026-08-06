using NSubstitute;
using Shouldly;
using SkillMatrix.Application.Features.Shifts;
using SkillMatrix.Domain.Repositories.Organization;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Features.Shifts;

/// <summary>
/// Covers the one rule specific to a shift: whether it crosses midnight is derived from its
/// times and is never accepted as caller input.
/// </summary>
public sealed class ShiftHandlerTests
{
    private readonly IShiftRepository shifts = Substitute.For<IShiftRepository>();
    private readonly Guid plantId = Guid.CreateVersion7();

    [Fact]
    public async Task Create_marks_a_shift_that_ends_before_it_starts_as_crossing_midnight()
    {
        var handler = new CreateShiftHandler(shifts);
        var command = new CreateShiftCommand(
            plantId, "S-C", "Night Shift", new TimeOnly(22, 0), new TimeOnly(6, 0));

        var result = await handler.Handle(command, CancellationToken.None);

        result.CrossesMidnight.ShouldBeTrue();
    }

    [Fact]
    public async Task Create_marks_a_same_day_shift_as_not_crossing_midnight()
    {
        var handler = new CreateShiftHandler(shifts);
        var command = new CreateShiftCommand(
            plantId, "S-A", "Day Shift", new TimeOnly(6, 0), new TimeOnly(14, 0));

        var result = await handler.Handle(command, CancellationToken.None);

        result.CrossesMidnight.ShouldBeFalse();
    }
}
