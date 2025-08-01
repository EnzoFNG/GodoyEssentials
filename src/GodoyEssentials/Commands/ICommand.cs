using GodoyEssentials.Primitives;
using MediatR;

namespace GodoyEssentials.Commands;

public interface ICommand : IRequest
{ }

public interface ICommand<out TResult> : IRequest<TResult>
    where TResult : Result
{ }