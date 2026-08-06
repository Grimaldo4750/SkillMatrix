using Mediator;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Shouldly;
using SkillMatrix.Application.Common.Abstractions;
using SkillMatrix.Application.Common.Behaviors;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Enums;
using SkillMatrix.Domain.Repositories.Evidence;
using Xunit;

namespace SkillMatrix.Application.UnitTests.Behaviors;

/// <summary>
/// Covers the pipeline behavior that is the sole writer of the audit trail: one entry per
/// staged change, the reason applied only when the command carries one, and — since a real
/// commit is out of scope for a unit test — that a capture failure propagates rather than being
/// swallowed, which is what causes the enclosing transaction behavior to never commit.
/// </summary>
public sealed class AuditBehaviorTests
{
    private readonly IAuditSnapshotSource snapshotSource = Substitute.For<IAuditSnapshotSource>();
    private readonly IAuditEntryRepository auditEntries = Substitute.For<IAuditEntryRepository>();
    private readonly ICurrentUser currentUser = Substitute.For<ICurrentUser>();
    private readonly IClock clock = Substitute.For<IClock>();

    private readonly AuditBehavior<TestCommand, string> behavior;
    private readonly DateTimeOffset now = new(2026, 7, 28, 12, 0, 0, TimeSpan.Zero);

    public AuditBehaviorTests()
    {
        currentUser.UserId.Returns("sim-training-admin-001");
        currentUser.DisplayName.Returns("Simulated Training Administrator");
        clock.UtcNow.Returns(now);

        behavior = new AuditBehavior<TestCommand, string>(snapshotSource, auditEntries, currentUser, clock);
    }

    [Fact]
    public async Task Handle_appends_one_entry_per_staged_change()
    {
        var changes = new[]
        {
            new PendingChange("Plant", Guid.CreateVersion7(), AuditAction.Created, null, "{}"),
            new PendingChange("Area", Guid.CreateVersion7(), AuditAction.Created, null, "{}"),
        };
        snapshotSource.CapturePendingChanges(Arg.Any<DateTimeOffset>()).Returns(changes);

        await behavior.Handle(new TestCommand(), Next("ok"), CancellationToken.None);

        auditEntries.Received(2).Append(Arg.Any<AuditEntry>());
    }

    [Fact]
    public async Task Handle_records_the_action_actor_and_instant_from_the_pending_change()
    {
        var entityId = Guid.CreateVersion7();
        var change = new PendingChange("Skill", entityId, AuditAction.Updated, "{\"a\":1}", "{\"a\":2}");
        snapshotSource.CapturePendingChanges(Arg.Any<DateTimeOffset>()).Returns([change]);

        AuditEntry? captured = null;
        auditEntries.Append(Arg.Do<AuditEntry>(entry => captured = entry));

        await behavior.Handle(new TestCommand(), Next("ok"), CancellationToken.None);

        captured.ShouldNotBeNull();
        captured!.EntityType.ShouldBe("Skill");
        captured.EntityId.ShouldBe(entityId);
        captured.Action.ShouldBe(AuditAction.Updated);
        captured.ActingUserId.ShouldBe("sim-training-admin-001");
        captured.ActingUserDisplayName.ShouldBe("Simulated Training Administrator");
        captured.OccurredOn.ShouldBe(now);
        captured.BeforeState.ShouldBe("{\"a\":1}");
        captured.AfterState.ShouldBe("{\"a\":2}");
    }

    [Fact]
    public async Task Handle_leaves_the_reason_null_for_a_command_that_does_not_carry_one()
    {
        snapshotSource.CapturePendingChanges(Arg.Any<DateTimeOffset>()).Returns(
            [new PendingChange("Skill", Guid.CreateVersion7(), AuditAction.Created, null, "{}")]);

        AuditEntry? captured = null;
        auditEntries.Append(Arg.Do<AuditEntry>(entry => captured = entry));

        await behavior.Handle(new TestCommand(), Next("ok"), CancellationToken.None);

        captured!.Reason.ShouldBeNull();
    }

    [Fact]
    public async Task Handle_applies_the_command_reason_to_every_entry_it_produces()
    {
        var reasonedBehavior = new AuditBehavior<TestReasonedCommand, string>(
            snapshotSource, auditEntries, currentUser, clock);

        snapshotSource.CapturePendingChanges(Arg.Any<DateTimeOffset>()).Returns(
            [new PendingChange("Area", Guid.CreateVersion7(), AuditAction.Deactivated, "{}", "{}")]);

        AuditEntry? captured = null;
        auditEntries.Append(Arg.Do<AuditEntry>(entry => captured = entry));

        var command = new TestReasonedCommand("Line decommissioned.");
        await reasonedBehavior.Handle(
            command,
            (message, cancellationToken) => ValueTask.FromResult("ok"),
            CancellationToken.None);

        captured!.Reason.ShouldBe("Line decommissioned.");
    }

    [Fact]
    public async Task Handle_does_not_audit_a_query()
    {
        var queryBehavior = new AuditBehavior<TestQuery, string>(snapshotSource, auditEntries, currentUser, clock);

        await queryBehavior.Handle(
            new TestQuery(),
            (message, cancellationToken) => ValueTask.FromResult("ok"),
            CancellationToken.None);

        snapshotSource.DidNotReceive().CapturePendingChanges(Arg.Any<DateTimeOffset>());
        auditEntries.DidNotReceive().Append(Arg.Any<AuditEntry>());
    }

    [Fact]
    public async Task Handle_propagates_a_capture_failure_instead_of_swallowing_it()
    {
        snapshotSource.CapturePendingChanges(Arg.Any<DateTimeOffset>()).Throws(new InvalidOperationException("capture failed"));

        await Should.ThrowAsync<InvalidOperationException>(
            async () => await behavior.Handle(new TestCommand(), Next("ok"), CancellationToken.None));

        // The failure propagating out of this innermost behavior is what stops the enclosing
        // transaction behavior from ever reaching its SaveChangesAsync call.
        auditEntries.DidNotReceive().Append(Arg.Any<AuditEntry>());
    }

    private static MessageHandlerDelegate<TestCommand, string> Next(string response) =>
        (message, cancellationToken) => ValueTask.FromResult(response);

    private sealed record TestCommand : ICommand<string>;

    private sealed record TestReasonedCommand(string Reason) : ICommand<string>, IReasonedCommand;

    private sealed record TestQuery : IQuery<string>;
}
