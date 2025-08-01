using GodoyEssentials.SignalR.Contracts;

namespace GodoyEssentials.SignalR.Services;

public interface ISignalRService
{
    Task<HttpResponseMessage> SendMessageAsync(SignalRMessage message, CancellationToken cancellationToken = default);
}