using GodoyEssentials.SignalR.Services;
using GodoyEssentials.SignalR.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;

namespace GodoyEssentials.SignalR.IoC;

public static class SignalRInjection
{
    public static IServiceCollection ConfigureSignalRClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<SignalRSettings>(
            configuration.GetSection(SignalRSettings.SignalR));

        services.AddHttpClient<ISignalRService, SignalRService>((sp, option) =>
        {
            var settings = sp.GetRequiredService<IOptions<SignalRSettings>>().Value;

            ArgumentNullException.ThrowIfNull(settings.XApiKey);
            ArgumentNullException.ThrowIfNull(settings.BaseAddress);
            ArgumentNullException.ThrowIfNull(settings.DefaultNotificationRoute);

            option.BaseAddress = new Uri(settings.BaseAddress);
            option.DefaultRequestHeaders.Add(name: "X-API-KEY", value: settings.XApiKey);

        }).AddTransientHttpErrorPolicy(policyBuilder =>
        {
            return policyBuilder.WaitAndRetryAsync(2, retryNumber =>
                TimeSpan.FromSeconds(5 * retryNumber));
        });

        return services;
    }
}