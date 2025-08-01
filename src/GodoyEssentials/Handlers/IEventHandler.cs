using GodoyEssentials.Events;
using MediatR;

namespace GodoyEssentials.Handlers;

public interface IEventHandler<in TEvent> :
    IRequestHandler<TEvent>
    where TEvent : IEvent;