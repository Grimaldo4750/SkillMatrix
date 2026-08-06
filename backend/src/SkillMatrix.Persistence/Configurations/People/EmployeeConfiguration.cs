using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Persistence.Configurations.People;

/// <summary>
/// Maps the workforce master. Employee number uniqueness is scoped to a plant resolved through
/// the current assignment, which a join cannot express as a database constraint, so it is
/// enforced by the handler through <see cref="Domain.Repositories.People.IEmployeeRepository" />
/// rather than by an index here.
/// </summary>
public sealed class EmployeeConfiguration : EntityConfiguration<Employee>
{
    /// <inheritdoc />
    protected override string Schema => SkillMatrixDbContext.PeopleSchema;

    /// <inheritdoc />
    protected override string TableName => "Employees";

    /// <inheritdoc />
    protected override void ConfigureEntity(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(employee => employee.EmployeeNumber).IsRequired().HasMaxLength(CodeLength);
        builder.Property(employee => employee.FirstName).IsRequired().HasMaxLength(NameLength);
        builder.Property(employee => employee.PaternalSurname).IsRequired().HasMaxLength(NameLength);
        builder.Property(employee => employee.MaternalSurname).HasMaxLength(NameLength);
        builder.Property(employee => employee.BirthDate).IsRequired();
        builder.Property(employee => employee.HireDate).IsRequired();
        builder.Property(employee => employee.CorporateEmail).HasMaxLength(NameLength);

        builder.Property(employee => employee.Curp)
            .IsRequired()
            .HasMaxLength(Curp.Length)
            .HasConversion(curp => curp.Value, value => Curp.Create(value));

        builder.Property(employee => employee.Rfc)
            .IsRequired()
            .HasMaxLength(13)
            .HasConversion(rfc => rfc.Value, value => Rfc.CreateForNaturalPerson(value));

        builder.Property(employee => employee.SocialSecurityNumber)
            .IsRequired()
            .HasMaxLength(SocialSecurityNumber.Length)
            .HasConversion(number => number.Value, value => SocialSecurityNumber.Create(value));

        builder.HasIndex(employee => employee.Curp).IsUnique();
        builder.HasIndex(employee => employee.EmployeeNumber);

        builder.HasIndex(employee => employee.CorporateEmail)
            .IsUnique()
            .HasFilter("[CorporateEmail] IS NOT NULL");

        builder.HasMany(employee => employee.Assignments)
            .WithOne(assignment => assignment.Employee)
            .HasForeignKey(assignment => assignment.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
