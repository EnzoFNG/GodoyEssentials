using GodoyEssentials.Commands;
using GodoyEssentials.Events;
using GodoyEssentials.Primitives;
using GodoyEssentials.Queries;
using MediatR;

namespace GodoyEssentials.Mediator;

public sealed class MediatorHandler(IMediator mediator) : IMediatorHandler
{
    public async ValueTask<Result> SendCommandAsync<T>(T command, CancellationToken cancellationToken)
        where T : Command<Result>
    {
        command.Validate();

        if (!command.IsValid)
            return Result.Fail(command.Notifications);

        return await mediator.Send(command, cancellationToken);
    }

    public async ValueTask<Result> SendQueryAsync<T>(T query, CancellationToken cancellationToken)
        where T : Query<Result>
    {
        query.Validate();

        if (!query.IsValid)
            return Result.Fail(query.Notifications);

        return await mediator.Send(query, cancellationToken);
    }

    public async Task ProcessEventsAsync<TEvent>(IEnumerable<TEvent> events, CancellationToken cancellationToken)
       where TEvent : IEvent
    {
        foreach (var @event in events)
            await DispatchEventAsync(@event, cancellationToken);
    }

    private async ValueTask DispatchEventAsync<TEvent>(TEvent @event, CancellationToken cancellationToken)
       where TEvent : IEvent
    {
        await mediator.Send(@event, cancellationToken);
    }
}