using Flunt.Notifications;

namespace GodoyEssentials.Primitives;

public abstract class BaseError : Notification
{
    protected BaseError(string message)
    {
        Key = GetType().Name;
        Message = message;
    }
}