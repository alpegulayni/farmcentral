using Amazon.S3;
using Amazon.S3.Model;
using FarmCentral.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace FarmCentral.Infrastructure.Storage;

public sealed class S3LivestockPhotoStorage : ILivestockPhotoStorage
{
    private readonly IAmazonS3 _s3;
    private readonly string _bucketName;

    public bool IsEnabled => true;

    public S3LivestockPhotoStorage(IAmazonS3 s3, IConfiguration configuration)
    {
        _s3 = s3;
        _bucketName = configuration["AWS:S3:LivestockPhotosBucket"] ?? string.Empty;
    }

    public async Task<string> UploadAsync(Guid livestockId, Stream content, string contentType, string fileExtension, CancellationToken cancellationToken)
    {
        EnsureBucketConfigured();
        var key = $"livestock/{livestockId}/{Guid.NewGuid():N}{fileExtension}";
        await _s3.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _bucketName,
            Key = key,
            InputStream = content,
            ContentType = contentType
        }, cancellationToken);
        return key;
    }

    public Task<string> GetReadUrlAsync(string objectKey, CancellationToken cancellationToken)
    {
        EnsureBucketConfigured();
        cancellationToken.ThrowIfCancellationRequested();
        var url = _s3.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = _bucketName,
            Key = objectKey,
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(15)
        });
        return Task.FromResult(url);
    }

    public async Task DeleteAsync(string objectKey, CancellationToken cancellationToken)
    {
        EnsureBucketConfigured();
        await _s3.DeleteObjectAsync(_bucketName, objectKey, cancellationToken);
    }

    private void EnsureBucketConfigured()
    {
        if (string.IsNullOrWhiteSpace(_bucketName) || _bucketName == "REPLACE_WITH_YOUR_BUCKET_NAME")
            throw new InvalidOperationException("Configure AWS:S3:LivestockPhotosBucket before uploading or viewing livestock photos.");
    }
}
