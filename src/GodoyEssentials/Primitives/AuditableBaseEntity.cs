namespace GodoyEssentials.Primitives;

public abstract class AuditableBaseEntity<T> : BaseEntity<T>, IAuditable where T : BaseEntity<T>
{
    protected AuditableBaseEntity()
    { }

    protected AuditableBaseEntity(Ulid createdBy, Ulid? modifiedBy) : base()
    {
        CreatedBy = createdBy;
        CreatedOn = DateTime.UtcNow;

        if (modifiedBy.HasValue)
        {
            ModifiedOn = DateTime.UtcNow;
            ModifiedBy = modifiedBy.Value;
        }
    }

    public Ulid CreatedBy { get; }

    public DateTime CreatedOn { get; }

    public Ulid? ModifiedBy { get; }

    public DateTime? ModifiedOn { get; }
}