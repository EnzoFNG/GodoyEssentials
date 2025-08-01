using EvoFootz.SDK.Extensions;
using GodoyEssentials.Enums;
using GodoyEssentials.Events;

namespace GodoyEssentials.Primitives;

public abstract class BaseEntity<T> : NotifiableObject<T>, IEqualityComparer<BaseEntity<T>> where T : BaseEntity<T>
{
    private readonly List<IDomainEvent> _domainEvents = [];

    protected BaseEntity() : base()
    {
        Id = Ulid.NewUlid();
        Status = EntityStatus.Active;
    }

    public Ulid Id { get; protected set; }

    public EntityStatus Status { get; protected set; }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    public Result InvalidThrow => Result.Fail(Notifications);

    public virtual bool Activate()
    {
        if (!IsValid)
            return false;

        Status = EntityStatus.Active;
        return true;
    }

    public virtual bool Deactivate()
    {
        if (!IsValid)
            return false;

        Status = EntityStatus.Inactive;
        return true;
    }

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }

    #region Equality
    public override bool Equals(object? obj)
        => obj is BaseEntity<T> entity && Id!.Equals(entity.Id);

    public bool Equals(BaseEntity<T>? x, BaseEntity<T>? y)
    {
        if (ReferenceEquals(x, y))
            return true;

        if (x is null)
            return false;

        if (y is null)
            return false;

        if (x.GetType() != y.GetType())
            return false;

        return x.Id.Equals(y.Id)
            && x.Status == y.Status;
    }

    public override int GetHashCode()
        => HashCode.Combine(Id, Status);

    public int GetHashCode(BaseEntity<T> obj)
        => HashCode.Combine(obj.Id, obj.Status);
    #endregion
}