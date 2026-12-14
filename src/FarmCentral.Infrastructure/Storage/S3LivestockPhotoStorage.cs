using Amazon.S3;
using Amazon.S3.Model;
using FarmCentral.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace FarmCentral.Infrastructure.Storage;

public sealed class S3LivestockPhotoStorage : ILivestockPhotoStorage
{
    private readonly IAmazonS3 _s3;
    private readonly string _bucketName;

    public S3LivestockPhotoStorage(IAmazonS3 s3, IConfiguration configuration)
    {
        _s3 = s3;
        _bucketName = configuration["AWS:S3:LivestockPhotosBucket"]
            ?? throw new InvalidOperationException("Configuration 'AWS:S3:LivestockPhotosBucket' is required.");
    }

    public async Task<string> UploadAsync(Guid livestockId, Stream content, string contentType, string fileExtension, CancellationToken cancellationToken)
    {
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
        await _s3.DeleteObjectAsync(_bucketName, objectKey, cancellationToken);
    }
}
