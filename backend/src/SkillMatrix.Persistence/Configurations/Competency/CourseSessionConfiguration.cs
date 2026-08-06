using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.Competency;

namespace SkillMatrix.Persistence.Configurations.Competency;

/// <summary>Maps delivered instances of a course.</summary>
public sealed class CourseSessionConfiguration : EntityConfiguration<CourseSession>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.CompetencySchema;

    /// <inheritdoc />
    protected override string TableName => "CourseSessions";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<CourseSession> builder)
    {
        builder.Property(session => session.StartDate).IsRequired();
        builder.Property(session => session.EndDate).IsRequired();
        builder.Property(session => session.Location).HasMaxLength(NameLength);
        builder.Property(session => session.Status).IsRequired();

        builder.HasOne(session => session.Course)
            .WithMany()
            .HasForeignKey(session => session.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(session => session.TrainingAgent)
            .WithMany()
            .HasForeignKey(session => session.TrainingAgentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(session => session.InstructorEmployee)
            .WithMany()
            .HasForeignKey(session => session.InstructorEmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(session => session.Attendees)
            .WithOne(attendee => attendee.CourseSession)
            .HasForeignKey(attendee => attendee.CourseSessionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
