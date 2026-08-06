using SkillMatrix.Domain.Entities.Organization;

namespace SkillMatrix.Domain.Repositories.Organization;

/// <summary>Data access for production lines of a department.</summary>
public interface IProductionLineRepository : ICatalogRepository<ProductionLine>
{
    /// <summary>
    /// Resolves the work centre a production line belongs to, by walking the department and
    /// area it sits under. Used to scope employee-number uniqueness, since an employee carries
    /// no direct plant reference of its own.
    /// </summary>
    /// <param name="id">Identifier of the production line.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>Identifier of the owning plant, or nothing when the line does not exist.</returns>
    Task<Guid?> ResolvePlantIdAsync(Guid id, CancellationToken cancellationToken);
}
