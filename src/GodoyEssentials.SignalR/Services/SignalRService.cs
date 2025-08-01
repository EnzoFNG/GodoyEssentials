using System.Net.Http.Json;
using System.Text.Json;
using GodoyEssentials.SignalR.Contracts;
using GodoyEssentials.SignalR.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GodoyEssentials.SignalR.Services;

internal sealed class SignalRService(
    HttpClient httpClient,
    IOptions<SignalRSettings> settings,
    ILogger<SignalRService> logger) : ISignalRService
{
    public async Task<HttpResponseMessage> SendMessageAsync(SignalRMessage message, CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await httpClient.PostAsJsonAsync(
                requestUri: settings.Value.DefaultNotificationRoute,
                value: message,
                options: GetJsonSerializerOptions(),
                cancellationToken: cancellationToken);

            return result;
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error sending message to SignalR.\n Inner exception: {0}", e.InnerException?.Message);
            throw;
        }
    }

    static JsonSerializerOptions GetJsonSerializerOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };

        return options;
    }
}