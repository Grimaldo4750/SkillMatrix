using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Persistence.Repositories.People;

/// <summary>
/// Data access for placement history. Assignments are appended and closed, never edited in
/// place, so the only mutation beyond insertion is closing the currently open period.
/// </summary>
public sealed class EmployeeAssignmentRepository : Repository<EmployeeAssignment>, IEmployeeAssignmentRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public EmployeeAssignmentRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public void Close(EmployeeAssignment entity) => Set.Update(entity);

    /// <inheritdoc />
    public Task<EmployeeAssignment?> GetOpenAsync(Guid employeeId, CancellationToken cancellationToken) =>
        Set.FirstOrDefaultAsync(
            assignment => assignment.EmployeeId == employeeId && assignment.EffectiveTo == null,
            cancellationToken);

    /// <inheritdoc />
    public async Task<IReadOnlyList<EmployeeAssignment>> GetHistoryAsync(
        Guid employeeId,
        CancellationToken cancellationToken) =>
        await Set.AsNoTracking()
            .Where(assignment => assignment.EmployeeId == employeeId)
            .OrderByDescending(assignment => assignment.EffectiveFrom)
            .ToListAsync(cancellationToken);

    /// <inheritdoc />
    protected override IQueryable<EmployeeAssignment> ApplyParentFilter(
        IQueryable<EmployeeAssignment> query,
        Guid? parentId) =>
        parentId is { } employeeId ? query.Where(assignment => assignment.EmployeeId == employeeId) : query;

    /// <inheritdoc />
    protected override IQueryable<EmployeeAssignment> Sort(
        IQueryable<EmployeeAssignment> query,
        CatalogQuery criteria) =>
        query.OrderByDescending(assignment => assignment.EffectiveFrom);
}
