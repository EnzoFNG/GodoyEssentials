using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class Money : ValueObject<Money>
{
    private Money()
    { }

    private Money(decimal value)
    {
        Value = value;
        Validate();
    }

    public decimal Value { get; private set; } = decimal.Zero;
    public int ValueInCents => (int)Value * 100;

    public static Money Zero => new(0);

    public static Money AssignValue(decimal value)
    {
        var money = new Money(value);

        return money;
    }

    public static implicit operator decimal(Money value) => value.Value;

    public static implicit operator Money(decimal value)
    {
        if (value < 0)
            return Zero;

        return AssignValue(value);
    }

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires.IsTrue(Value >= 0, Key, MONEY_CANNOT_BE_NEGATIVE_MESSAGE));
    }
}