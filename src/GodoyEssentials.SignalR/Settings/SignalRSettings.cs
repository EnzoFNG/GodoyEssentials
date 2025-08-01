using Microsoft.Extensions.Options;

namespace GodoyEssentials.SignalR.Settings;

public sealed class SignalRSettings : IOptions<SignalRSettings>
{
    public const string SignalR = nameof(SignalR);

    public required string BaseAddress { get; init; }

    public required string DefaultNotificationRoute { get; init; }

    public required string XApiKey { get; init; }

    SignalRSettings IOptions<SignalRSettings>.Value => this;
}