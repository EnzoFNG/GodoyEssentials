using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace GodoyEssentials.RabbitMQ;

public static class RabbitMQInjector
{
    public static IServiceCollection ConfigureRabbitMQ(
        this IServiceCollection services,
        IConfiguration configuration,
        Type[]? consumers = null)
    {
        services.Configure<RabbitMQSettings>(
            configuration.GetSection("RabbitMQSettings"));

        services.AddSingleton(sp =>
            sp.GetRequiredService<IOptions<RabbitMQSettings>>().Value);

        services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.SetKebabCaseEndpointNameFormatter();

            if (consumers is not null)
            {
                foreach (var consumer in consumers)
                {
                    busConfigurator.AddConsumer(consumer);
                }
            }

            busConfigurator.UsingRabbitMq((context, configurator) =>
            {
                var settings = context.GetRequiredService<RabbitMQSettings>();

                configurator.Host(new Uri(settings.Host), h =>
                {
                    h.Username(settings.Username);
                    h.Password(settings.Password);
                });

                configurator.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}