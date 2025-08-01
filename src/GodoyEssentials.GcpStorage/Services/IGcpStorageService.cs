using GodoyEssentials.Api.IoC;

namespace GodoyEssentials.GcpStorage.Services;

public interface IGcpStorageService : IScopedService
{
    Task<string> UploadFileAsync(string fileName, Stream fileStream, string contentType, CancellationToken cancellationToken = default);
    Task<Stream?> DownloadFileAsync(string fileName, CancellationToken cancellationToken = default);
    Task DeleteFileAsync(string fileName, CancellationToken cancellationToken = default);
    Task<string> UpdateFileAsync(string fileName, Stream newFileStream, string contentType, CancellationToken cancellationToken = default);
}
