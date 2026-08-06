using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Persistence;

/// <summary>Commits the changes repositories staged during one operation.</summary>
public sealed class UnitOfWork : IUnitOfWork
{
    private readonly SkillMatrixDbContext context;

    /// <summary>Creates the unit of work over the given session.</summary>
    /// <param name="context">The session whose staged changes are committed.</param>
    public UnitOfWork(SkillMatrixDbContext context) => this.context = context;

    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);
}
