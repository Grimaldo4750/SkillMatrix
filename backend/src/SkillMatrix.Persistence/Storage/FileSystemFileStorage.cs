using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using SkillMatrix.Application.Common.Abstractions;

namespace SkillMatrix.Persistence.Storage;

/// <summary>
/// Stores evidence binaries on a configurable local disk or UNC path. Content is addressed by
/// its SHA-256 hash so that the same bytes always resolve to the same key, and the key never
/// reveals the original file name.
/// </summary>
public sealed class FileSystemFileStorage : IFileStorage
{
    private readonly string rootPath;

    /// <summary>Creates the storage over the configured root.</summary>
    /// <param name="options">The storage configuration.</param>
    public FileSystemFileStorage(IOptions<FileSystemStorageOptions> options) =>
        rootPath = options.Value.RootPath;

    /// <inheritdoc />
    public async Task<StoredFile> StoreAsync(
        Stream content,
        string originalFileName,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(originalFileName);

        Directory.CreateDirectory(rootPath);

        var extension = Path.GetExtension(originalFileName);
        var temporaryKey = $"{Guid.CreateVersion7():N}{extension}";
        var temporaryPath = Path.Combine(rootPath, temporaryKey);

        long sizeBytes;
        string hash;

        await using (var destination = File.Create(temporaryPath))
        using (var sha256 = SHA256.Create())
        {
            await content.CopyToAsync(destination, cancellationToken);
            destination.Position = 0;

            var hashBytes = await sha256.ComputeHashAsync(destination, cancellationToken);
            hash = Convert.ToHexStringLower(hashBytes);
            sizeBytes = destination.Length;
        }

        var finalKey = $"{hash}{extension}";
        var finalPath = Path.Combine(rootPath, finalKey);

        if (File.Exists(finalPath))
        {
            File.Delete(temporaryPath);
        }
        else
        {
            File.Move(temporaryPath, finalPath);
        }

        return new StoredFile(finalKey, hash, sizeBytes);
    }

    /// <inheritdoc />
    public Task<Stream> OpenAsync(string storageKey, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(storageKey);

        var path = Path.Combine(rootPath, storageKey);

        return Task.FromResult<Stream>(File.OpenRead(path));
    }
}
