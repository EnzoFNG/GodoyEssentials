using GodoyEssentials.Primitives;
using GodoyEssentials.Queries;
using MediatR;

namespace GodoyEssentials.Handlers;

public interface IQueryHandler<in TQuery> :
    IRequestHandler<TQuery>
    where TQuery : IQuery;

public interface IQueryHandler<in TQuery, TResult> :
    IRequestHandler<TQuery, TResult>
    where TQuery : Query<TResult>
    where TResult : Result;