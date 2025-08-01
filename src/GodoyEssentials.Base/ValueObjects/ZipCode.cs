using Flunt.Extensions.Br.Validations;
using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class ZipCode : ValueObject<ZipCode>
{
    private ZipCode()
    { }

    private ZipCode(string number)
    {
        Number = number.RemoveSpecialCharacters();
        Validate();
    }

    public string Number { get; private set; } = string.Empty;

    public static ZipCode Create(string number)
        => new(number);

    protected internal override void Validate()
    {
        AddNotifications(ContractRequires.IsZipCode(ToFormattedString(), Key, ZIP_CODE_IS_INVALID));
    }

    public static implicit operator string(ZipCode zipCode) => zipCode.ToFormattedString();

    public static implicit operator ZipCode(string value) => Create(value);

    public override string ToString() => Number;

    public string ToFormattedString()
    {
        var cepFirstNumbers = Number[..5];
        var cepLastNumbers = Number[..3];

        var formatted = $"{cepFirstNumbers}-{cepLastNumbers}";

        return formatted;
    }
}