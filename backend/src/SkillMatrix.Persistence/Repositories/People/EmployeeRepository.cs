using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.People;
using SkillMatrix.Domain.ValueObjects;

namespace SkillMatrix.Persistence.Repositories.People;

/// <summary>
/// Data access for the workforce master. Employee number uniqueness is resolved against the
/// worker's current open assignment, since the entity itself carries no direct plant reference.
/// </summary>
public sealed class EmployeeRepository : CatalogRepositoryBase<Employee>, IEmployeeRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public EmployeeRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        EmployeeNumberExistsAsync(code, scopeId ?? Guid.Empty, excludingId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> CurpExistsAsync(Curp curp, Guid? excludingId, CancellationToken cancellationToken) =>
        Set.AnyAsync(
            employee => employee.Curp == curp && (excludingId == null || employee.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> EmployeeNumberExistsAsync(
        string employeeNumber,
        Guid plantId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            employee => employee.EmployeeNumber == employeeNumber
                && employee.Assignments.Any(assignment =>
                    assignment.EffectiveTo == null && assignment.ProductionLine!.Department!.Area!.PlantId == plantId)
                && (excludingId == null || employee.Id != excludingId),
            cancellationToken);

    /// <inheritdoc />
    public Task<int> CountActiveByPlantAsync(Guid plantId, CancellationToken cancellationToken) =>
        Set.CountAsync(
            employee => employee.IsActive
                && employee.Assignments.Any(assignment =>
                    assignment.EffectiveTo == null && assignment.ProductionLine!.Department!.Area!.PlantId == plantId),
            cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<Employee> ApplySearch(IQueryable<Employee> query, string search) =>
        query.Where(employee =>
            employee.FirstName.Contains(search)
            || employee.PaternalSurname.Contains(search)
            || employee.EmployeeNumber.Contains(search));

    /// <inheritdoc />
    protected override IQueryable<Employee> Sort(IQueryable<Employee> query, CatalogQuery criteria) =>
        (criteria.SortBy, criteria.SortDescending) switch
        {
            (CatalogSortField.Code, false) => query.OrderBy(employee => employee.EmployeeNumber),
            (CatalogSortField.Code, true) => query.OrderByDescending(employee => employee.EmployeeNumber),
            (CatalogSortField.CreatedOn, false) => query.OrderBy(employee => employee.CreatedOn),
            (CatalogSortField.CreatedOn, true) => query.OrderByDescending(employee => employee.CreatedOn),
            (_, false) => query.OrderBy(employee => employee.PaternalSurname).ThenBy(employee => employee.FirstName),
            (_, true) => query.OrderByDescending(employee => employee.PaternalSurname).ThenByDescending(employee => employee.FirstName),
        };
}
