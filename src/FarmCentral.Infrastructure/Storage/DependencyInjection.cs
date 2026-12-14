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
        services.AddDefaultAWSOptions(configuration.GetAWSOptions());
        services.AddAWSService<IAmazonS3>();
        services.AddScoped<ILivestockPhotoStorage, S3LivestockPhotoStorage>();
        return services;
    }
}
