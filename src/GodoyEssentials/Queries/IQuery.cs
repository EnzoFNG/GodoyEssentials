using GodoyEssentials.Primitives;
using MediatR;

namespace GodoyEssentials.Queries;

public interface IQuery : IRequest
{ }

public interface IQuery<out TResult> : IRequest<TResult>
    where TResult : Result
{ }