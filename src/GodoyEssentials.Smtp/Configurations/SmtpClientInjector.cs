using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GodoyEssentials.Smtp.Configurations;

public static class SmtpClientInjector
{
    public static IServiceCollection ConfigureSmtpClient(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.Configure<SmtpClientSettings>(configuration.GetSection("SmtpClient"));

        return services;
    }
}
