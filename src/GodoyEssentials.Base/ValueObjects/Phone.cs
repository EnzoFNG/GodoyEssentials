using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Api.Primitives;
using GodoyEssentials.Base.Extensions;

namespace GodoyEssentials.Base.ValueObjects;

public sealed partial class Phone : ValueObject<Phone>
{
    private Phone() { }

    private Phone(string number)
    {
        Number = number;
        Validate();
    }

    public string Number { get; private set; } = string.Empty;
    public static ushort CountryCode => 55;
    public ushort AreaCode => ToCleanedString().Substring(2, 2).ToUShort();

    public static Phone Create(string number)
        => new(number);

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires
            .IsTrue(PhoneNumberRegex().IsMatch(Number), Key, PHONE_NUMBER_IS_INVALID_MESSAGE));
    }

    public override string ToString() => Number;

    public string ToCleanedString() => Number.GetCleanNumber();

    public string ToFormattedString() => this.GetFormatNumber();
}