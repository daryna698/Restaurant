using Application.Common.Interfaces.Services;
using Infrastructure.Settings;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services;

public class LocalFileStorage(IOptions<FileStorageSettings> options) : IFileStorage
{
    private readonly string _basePath = options.Value.BasePath;

    public async Task SaveAsync(string relativePath, Stream content, CancellationToken cancellationToken)
    {
        var fullPath = Path.Combine(_basePath, relativePath);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await content.CopyToAsync(fileStream, cancellationToken);
    }
}