using GodoyEssentials.Commands;
using GodoyEssentials.Events;
using GodoyEssentials.Primitives;
using GodoyEssentials.Queries;

namespace GodoyEssentials.Mediator;

public interface IMediatorHandler
{
    ValueTask<Result> SendCommandAsync<TCommand>(TCommand command, CancellationToken cancellationToken)
        where TCommand : Command<Result>;

    ValueTask<Result> SendQueryAsync<TQuery>(TQuery query, CancellationToken cancellationToken)
        where TQuery : Query<Result>;

    Task ProcessEventsAsync<TEvent>(IEnumerable<TEvent> events, CancellationToken cancellationToken)
        where TEvent : IEvent;
}