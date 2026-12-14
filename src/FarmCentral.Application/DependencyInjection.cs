using System.Reflection;
using FarmCentral.Application.Livestock;
using Microsoft.Extensions.DependencyInjection;

namespace FarmCentral.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(configuration =>
            configuration.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddSingleton<ILivestockStore, InMemoryLivestockStore>();

        return services;
    }
}
