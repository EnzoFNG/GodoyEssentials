namespace GodoyEssentials.Events;

public interface IIntegrationEvent : IEvent
{
    public DateTime OcurredAt { get; }
}