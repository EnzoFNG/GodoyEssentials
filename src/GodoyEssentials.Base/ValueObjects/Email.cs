using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class Email : ValueObject<Email>
{
    private Email() { }

    private Email(string address)
    {
        Address = address;
        Validate();
    }

    public string Address { get; private set; } = string.Empty;

    public static Email Create(string address)
        => new(address);

    protected internal override void Validate()
        => AddNotifications(ContractRequires.IsEmail(Address, Key, EMAIL_IS_INVALID_MESSAGE));

    public override string ToString() => Address;

    public static bool operator ==(Email thisObj, string email) => thisObj.Address == email;

    public static bool operator !=(Email thisObj, string email) => !(thisObj.Address == email);

    public static implicit operator string(Email email) => email.Address;

    public static explicit operator Email(string email) => Create(email);

    public override bool Equals(object? obj)
    {
        if (obj is Email email)
            return Address == email.Address;

        return false;
    }

    public override int GetHashCode() => Address.GetHashCode();
}