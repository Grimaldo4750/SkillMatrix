using Microsoft.EntityFrameworkCore;
using SkillMatrix.Domain.Entities.Evidence;
using SkillMatrix.Domain.Repositories;
using SkillMatrix.Domain.Repositories.Evidence;

namespace SkillMatrix.Persistence.Repositories.Evidence;

/// <summary>Data access for evidence document metadata.</summary>
public sealed class DocumentRepository : Repository<Document>, IDocumentRepository
{
    /// <summary>Creates the repository over the given session.</summary>
    /// <param name="context">The session the repository reads from and stages changes on.</param>
    public DocumentRepository(SkillMatrixDbContext context)
        : base(context)
    {
    }

    /// <inheritdoc />
    public Task<bool> HashExistsForOwnerAsync(
        string ownerEntityType,
        Guid ownerEntityId,
        string sha256Hash,
        CancellationToken cancellationToken) =>
        Set.AnyAsync(
            document => document.OwnerEntityType == ownerEntityType
                && document.OwnerEntityId == ownerEntityId
                && document.Sha256Hash == sha256Hash,
            cancellationToken);
}
