namespace FarmCentral.Application.Abstractions;

public interface ILivestockPhotoStorage
{
    bool IsEnabled { get; }
    Task<string> UploadAsync(Guid livestockId, Stream content, string contentType, string fileExtension, CancellationToken cancellationToken);
    Task<string> GetReadUrlAsync(string objectKey, CancellationToken cancellationToken);
    Task DeleteAsync(string objectKey, CancellationToken cancellationToken);
}
