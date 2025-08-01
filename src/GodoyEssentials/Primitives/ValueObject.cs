namespace GodoyEssentials.Primitives;

public abstract class ValueObject<T>() : NotifiableObject<T>() where T : ValueObject<T>;