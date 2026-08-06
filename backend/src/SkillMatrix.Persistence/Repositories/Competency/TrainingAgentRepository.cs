using SkillMatrix.Domain.Entities.Competency;
using SkillMatrix.Domain.Repositories.Competency;

namespace SkillMatrix.Persistence.Repositories.Competency;

/// <summary>
/// Data access for whoever delivers training. Agents have no code of their own; internal agents
/// are identified by their employee, external agents by their STPS registration number checked
/// at the handler level, so <see cref="CodeExistsAsync" /> always reports no match.
/// </summary>
public sealed class TrainingAgentRepository : CatalogRepositoryBase<TrainingAgent>, ITrainingAgentRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public TrainingAgentRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public override Task<bool> CodeExistsAsync(
        string code,
        Guid? scopeId,
        Guid? excludingId,
        CancellationToken cancellationToken) =>
        Task.FromResult(false);

    /// <inheritdoc />
    protected override IQueryable<TrainingAgent> ApplySearch(IQueryable<TrainingAgent> query, string search) =>
        query.Where(agent => agent.LegalName != null && agent.LegalName.Contains(search));
}
