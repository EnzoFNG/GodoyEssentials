using GodoyEssentials.SignalR.Contracts;
using System.Text.Json;

namespace GodoyEssentials.SignalR.Helpers;

public static class SignalRMessageBuilder
{
    public static SignalRMessage Build<TBody>(
        string notificationTitle,
        TBody body,
        string[] userIds,
        string method)
    {
        var jsonBody = JsonSerializer.Serialize(body);

        return new SignalRMessage
        {
            Title = notificationTitle,
            Body = jsonBody,
            DestinataryIds = userIds,
            OriginType = SignalROriginType.Message,
            Method = method
        };
    }

    public static SignalRMessage Build<TBody>(
        string notificationTitle,
        TBody body,
        string userId,
        string method)
    {
        var jsonBody = JsonSerializer.Serialize(body);

        return new SignalRMessage
        {
            Title = notificationTitle,
            Body = jsonBody,
            DestinataryIds = [userId.ToString()],
            OriginType = SignalROriginType.Message,
            Method = method
        };
    }
}