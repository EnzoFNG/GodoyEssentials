using GodoyEssentials.Commands;
using GodoyEssentials.Primitives;
using MediatR;

namespace GodoyEssentials.Handlers;

public interface ICommandHandler<in TCommand> :
    IRequestHandler<TCommand>
    where TCommand : ICommand;

public interface ICommandHandler<in TCommand, TResult> :
    IRequestHandler<TCommand, TResult>
    where TCommand : Command<TResult>
    where TResult : Result;