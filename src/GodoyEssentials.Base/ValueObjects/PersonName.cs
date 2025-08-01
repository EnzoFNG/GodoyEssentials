using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Api.Primitives;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class PersonName : ValueObject<PersonName>
{
    private const uint FIRST_NAME_MINIMUM_LENGTH = 2;
    private const uint FIRST_NAME_MAXIMUM_LENGTH = 50;
    private const uint LAST_NAME_MINIMUM_LENGTH = 2;
    private const uint LAST_NAME_MAXIMUM_LENGTH = 50;
    private const uint FULL_NAME_MAXIMUM_LENGTH = FIRST_NAME_MAXIMUM_LENGTH + LAST_NAME_MAXIMUM_LENGTH + 1;

    private const string FIRST_NAME_DESCRIPTION = "Primeiro Nome";
    private const string LAST_NAME_DESCRIPTION = "Sobrenome";
    private const string FULL_NAME_DESCRIPTION = "Nome Completo";

    private PersonName() { }

    private PersonName(string firstName, string? lastName = null)
    {
        FirstName = firstName;
        LastName = lastName;
        FullName = GetFullName();
        Validate();
    }

    public string FirstName { get; private set; } = string.Empty;
    public string? LastName { get; private set; }
    public string FullName { get; private set; } = string.Empty;

    public static PersonName Create(string firstName, string? lastName = null)
        => new(firstName, lastName);

    private string GetFullName()
    {
        return LastName is null
            ? FirstName
            : $"{FirstName} {LastName}";
    }

    protected internal override void Validate()
    {
        if (LastName is not null)
        {
            AddNotifications(
                ContractRequires
                 .IsFalse(
                    LastName.IsEmpty(),
                    Key,
                    TEXT_CANNOT_BE_EMPTY_MESSAGE(LAST_NAME_DESCRIPTION))
                 .IsGreaterOrEqualsThan(
                    LastName.Length,
                    LAST_NAME_MINIMUM_LENGTH,
                    Key,
                    TEXT_MINIMUM_LENGTH_MESSAGE(LAST_NAME_DESCRIPTION, LAST_NAME_MINIMUM_LENGTH))
                 .IsLowerOrEqualsThan(
                    LastName.Length,
                    LAST_NAME_MAXIMUM_LENGTH,
                    Key,
                    TEXT_MAXIMUM_LENGTH_MESSAGE(LAST_NAME_DESCRIPTION, LAST_NAME_MAXIMUM_LENGTH)));
        }

        AddNotifications(
            ContractRequires
            .IsFalse(FirstName.IsEmpty(), Key, TEXT_CANNOT_BE_EMPTY_MESSAGE(FIRST_NAME_DESCRIPTION))
            .IsGreaterOrEqualsThan(
                FirstName.Length,
                FIRST_NAME_MINIMUM_LENGTH,
                Key,
                TEXT_MINIMUM_LENGTH_MESSAGE(FIRST_NAME_DESCRIPTION, FIRST_NAME_MINIMUM_LENGTH))
            .IsLowerOrEqualsThan(
                FirstName.Length,
                FIRST_NAME_MAXIMUM_LENGTH,
                Key,
                TEXT_MAXIMUM_LENGTH_MESSAGE(FIRST_NAME_DESCRIPTION, FIRST_NAME_MAXIMUM_LENGTH))
            .IsFalse(
                FullName.IsEmpty(),
                Key,
                TEXT_CANNOT_BE_EMPTY_MESSAGE(FULL_NAME_DESCRIPTION))
            .IsLowerOrEqualsThan(
                FullName.Length,
                FULL_NAME_MAXIMUM_LENGTH,
                Key,
                TEXT_MAXIMUM_LENGTH_MESSAGE(FULL_NAME_DESCRIPTION, FULL_NAME_MAXIMUM_LENGTH)));
    }

    public override string ToString() => FullName;

    public static bool operator ==(PersonName thisObj, string personName) => thisObj.FullName == personName;

    public static bool operator !=(PersonName thisObj, string personName) => !(thisObj.FullName == personName);

    public static implicit operator string(PersonName personName) => personName.FullName;

    public static explicit operator PersonName(string personName) => Create(personName);

    public override bool Equals(object? obj)
    {
        if (obj is PersonName personName)
            return FullName == personName.FullName;

        return false;
    }

    public override int GetHashCode() => FirstName.GetHashCode() + (LastName ?? string.Empty).GetHashCode() + FullName.GetHashCode();
}