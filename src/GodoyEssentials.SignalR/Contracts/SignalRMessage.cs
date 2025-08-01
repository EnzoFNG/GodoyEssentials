namespace GodoyEssentials.SignalR.Contracts;

public sealed class SignalRMessage
{
    public required string Title { get; set; }

    public required string Body { get; set; }

    public required SignalROriginType OriginType { get; set; } = SignalROriginType.SystemMessage;

    public required string Method { get; set; } = "ReceiveNotification";

    public required string[] DestinataryIds { get; set; }
}