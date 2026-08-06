using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.People;
using SkillMatrix.Domain.Repositories.People;

namespace SkillMatrix.Persistence.Repositories.People;

/// <summary>Data access for the association between workers and identity provider accounts.</summary>
public sealed class EmployeeIdentityRepository : Repository<EmployeeIdentity>, IEmployeeIdentityRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public EmployeeIdentityRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public Task<EmployeeIdentity?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken) =>
        Set.FirstOrDefaultAsync(identity => identity.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public Task<EmployeeIdentity?> GetByEmployeeIdAsync(Guid employeeId, CancellationToken cancellationToken) =>
        Set.FirstOrDefaultAsync(identity => identity.Id == employeeId, cancellationToken);

    /// <inheritdoc />
    public Task<bool> UserIsLinkedAsync(Guid userId, CancellationToken cancellationToken) =>
        Set.AnyAsync(identity => identity.UserId == userId, cancellationToken);

    /// <inheritdoc />
    public async Task<Guid?> GetEmployeeIdForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var employeeIds = await Set
            .AsNoTracking()
            .Where(identity => identity.UserId == userId)
            .Select(identity => identity.Id)
            .Take(1)
            .ToListAsync(cancellationToken);

        return employeeIds.Count == 0 ? null : employeeIds[0];
    }
}
