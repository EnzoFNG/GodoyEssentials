using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GodoyEssentials.GcpStorage;

public static class GcpStorageInjection
{
    public static IServiceCollection ConfigureGcpStorage(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.Configure<GcpStorageSettings>(configuration.GetSection("GcpStorage"));

        return services;
    }
}