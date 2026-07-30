using SkillMatrix.Domain.Entities.Evidence;

namespace SkillMatrix.Domain.Repositories.Evidence;

/// <summary>Data access for evidence document metadata.</summary>
public interface IDocumentRepository : IReadRepository<Document>
{
    /// <summary>Stages new document metadata for insertion.</summary>
    /// <param name="entity">The metadata to insert.</param>
    void Add(Document entity);

    /// <summary>Indicates whether a record already carries a document with the given content hash.</summary>
    /// <param name="ownerEntityType">Name of the entity type the document evidences.</param>
    /// <param name="ownerEntityId">Identifier of the record the document evidences.</param>
    /// <param name="sha256Hash">Hash of the content.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns><see langword="true"/> when the same content is already attached.</returns>
    Task<bool> HashExistsForOwnerAsync(
        string ownerEntityType,
        Guid ownerEntityId,
        string sha256Hash,
        CancellationToken cancellationToken);
}
