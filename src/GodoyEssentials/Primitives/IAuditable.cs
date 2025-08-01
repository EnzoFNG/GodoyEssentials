namespace GodoyEssentials.Primitives;

public interface IAuditable
{
    Ulid CreatedBy { get; }

    DateTime CreatedOn { get; }

    Ulid? ModifiedBy { get; }

    DateTime? ModifiedOn { get; }
}