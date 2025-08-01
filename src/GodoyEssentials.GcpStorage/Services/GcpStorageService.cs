using Google.Apis.Auth.OAuth2;
using Google.Cloud.Storage.V1;
using Microsoft.Extensions.Options;

namespace GodoyEssentials.GcpStorage.Services;

public sealed class GcpStorageService : IGcpStorageService
{
    private readonly StorageClient _storageClient;
    private readonly string _bucketName;

    public GcpStorageService(IOptions<GcpStorageSettings> gcpSettings)
    {
        var gcpSettingsValue = gcpSettings.Value;

        var credentialsPath = Path.Combine(AppContext.BaseDirectory, "Properties", gcpSettingsValue.CredentialsPath);
        var googleCredential = GoogleCredential.FromFile(credentialsPath);

        _storageClient = StorageClient.Create(googleCredential);
        _bucketName = gcpSettingsValue.BucketName;
    }

    public async Task<string> UploadFileAsync(string fileName, Stream fileStream, string contentType, CancellationToken cancellationToken = default)
    {
        var storageObject = await _storageClient.UploadObjectAsync(_bucketName, fileName, contentType, fileStream, cancellationToken: cancellationToken);

        var objectUrl = storageObject.MediaLink;

        return objectUrl;
    }

    public async Task<string> UpdateFileAsync(string fileName, Stream newFileStream, string contentType, CancellationToken cancellationToken = default)
    {
        await DeleteFileAsync(fileName, cancellationToken);
        return await UploadFileAsync(fileName, newFileStream, contentType, cancellationToken);
    }

    public async Task<Stream?> DownloadFileAsync(string fileName, CancellationToken cancellationToken = default)
    {
        var memoryStream = new MemoryStream();
        await _storageClient.DownloadObjectAsync(_bucketName, fileName, memoryStream, cancellationToken: cancellationToken);
        memoryStream.Seek(0, SeekOrigin.Begin);
        return memoryStream;
    }

    public async Task DeleteFileAsync(string fileName, CancellationToken cancellationToken = default)
    {
        await _storageClient.DeleteObjectAsync(_bucketName, fileName, cancellationToken: cancellationToken);
    }
}