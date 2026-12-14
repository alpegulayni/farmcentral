using Amazon.S3;
using Amazon.Extensions.NETCore.Setup;
using FarmCentral.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmCentral.Infrastructure.Storage;

public static class DependencyInjection
{
    public static IServiceCollection AddLivestockPhotoStorage(this IServiceCollection services, IConfiguration configuration)
    {
        // Read the setting directly to avoid requiring the Configuration.Binder package.
        var useS3 = !bool.TryParse(configuration["Storage:UseS3"], out var configuredValue) || configuredValue;
        if (!useS3)
        {
            services.AddScoped<ILivestockPhotoStorage, DisabledLivestockPhotoStorage>();
            return services;
        }

        services.AddDefaultAWSOptions(configuration.GetAWSOptions());
        services.AddAWSService<IAmazonS3>();
        services.AddScoped<ILivestockPhotoStorage, S3LivestockPhotoStorage>();
        return services;
    }
}

internal sealed class DisabledLivestockPhotoStorage : ILivestockPhotoStorage
{
    public bool IsEnabled => false;

    public Task<string> UploadAsync(Guid livestockId, Stream content, string contentType, string fileExtension, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("Livestock photo storage is disabled in this environment.");

    public Task<string> GetReadUrlAsync(string objectKey, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("Livestock photo storage is disabled in this environment.");

    public Task DeleteAsync(string objectKey, CancellationToken cancellationToken) =>
        throw new InvalidOperationException("Livestock photo storage is disabled in this environment.");
}
