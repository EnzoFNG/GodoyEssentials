using Flunt.Notifications;
using GodoyEssentials.Primitives;
using MediatR;

namespace GodoyEssentials.Queries;

public abstract class Query : NotifiableQuery<Notification>,
    IQuery,
    IBaseRequest;

public abstract class Query<TResult> : NotifiableQuery<Notification>,
    IQuery<TResult>,
    IBaseRequest
    where TResult : Result;