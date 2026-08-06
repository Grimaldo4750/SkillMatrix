using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps a worker's participation in a delivered session.</summary>
public sealed class CourseSessionAttendeeConfiguration : EntityConfiguration<CourseSessionAttendee>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "CourseSessionAttendees";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourseSessionAttendee> builder)
    {
        builder.Property(attendee => attendee.Attended).IsRequired();
        builder.Property(attendee => attendee.Score).HasPrecision(5, 2);

        builder.HasOne(attendee => attendee.Employee)
            .WithMany()
            .HasForeignKey(attendee => attendee.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(attendee => new { attendee.CourseSessionId, attendee.EmployeeId }).IsUnique();
    }
}
