using FarmCentral.Infrastructure.Persistence;
using FarmCentral.Infrastructure.Storage;
using FarmCentral.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FarmCentral.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("FarmCentral");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The SQL Server connection string 'ConnectionStrings:FarmCentral' is not configured. " +
                "Set the ConnectionStrings__FarmCentral environment variable or use .NET User Secrets.");
        }

        services.AddDbContext<FarmCentralDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IFarmCentralDbContext>(provider =>
            provider.GetRequiredService<FarmCentralDbContext>());

        services.AddLivestockPhotoStorage(configuration);

        return services;
    }
}
