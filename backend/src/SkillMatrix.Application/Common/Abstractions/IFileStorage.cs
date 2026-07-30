namespace SkillMatrix.Application.Common.Abstractions;

/// <summary>
/// Where the binary content of an evidence document lives. The abstraction exists so that a
/// later move to object storage is one implementation change rather than a rewrite.
/// </summary>
public interface IFileStorage
{
    /// <summary>Stores content and reports the key and hash needed to retrieve and verify it.</summary>
    /// <param name="content">The content to store.</param>
    /// <param name="originalFileName">File name as captured, used to derive an extension.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>The storage key, the content hash, and the number of bytes written.</returns>
    Task<StoredFile> StoreAsync(
        Stream content,
        string originalFileName,
        CancellationToken cancellationToken);

    /// <summary>Opens previously stored content for reading.</summary>
    /// <param name="storageKey">The key reported when the content was stored.</param>
    /// <param name="cancellationToken">Token that cancels the operation.</param>
    /// <returns>A readable stream over the content.</returns>
    Task<Stream> OpenAsync(string storageKey, CancellationToken cancellationToken);
}
