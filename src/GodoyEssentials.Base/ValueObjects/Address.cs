using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Api.Primitives;
using GodoyEssentials.Base.Enums;

namespace GodoyEssentials.Base.ValueObjects;

public sealed class Address : ValueObject<Address>
{
    private Address()
    { }

    private Address(
       string street,
       string number,
       string neighborhood,
       string city,
       State state,
       ZipCode zipCode,
       string? complement = null)
    {
        Street = street;
        Number = number;
        Complement = complement;
        Neighborhood = neighborhood;
        City = city;
        State = state;
        ZipCode = zipCode;
        Validate();
    }

    public ZipCode ZipCode { get; private set; } = default!;
    public string Street { get; private set; } = default!;
    public string Number { get; private set; } = default!;
    public string? Complement { get; private set; } = default!;
    public string Neighborhood { get; private set; } = default!;
    public string City { get; private set; } = default!;
    public State State { get; private set; } = default!;

    public static Address Create(
        string street,
        string number,
        string neighborhood,
        string city,
        State state,
        ZipCode zipCode,
        string? complement = null)
    {
        return new(street, number, neighborhood, city, state, zipCode, complement);
    }

    #region Validations
    protected internal override void Validate()
    {
        AddNotifications(ZipCode);
        ValidateStreet();
        ValidateNumber();
        ValidateNeighborhood();
        ValidateCity();

        if (Complement is not null)
            ValidateComplement();
    }

    private void ValidateStreet()
        => AddNotifications(
            ContractRequires
            .IsFalse(Street.IsEmpty(), Key, STREET_CANNOT_BE_EMPTY_MESSAGE)
            .IsGreaterOrEqualsThan(Street.Length, 3, Key, STREET_MINIMUM_LENGTH_MESSAGE)
            .IsLowerOrEqualsThan(Street.Length, 50, Key, STREET_MAXIMUM_LENGTH_MESSAGE)
            );

    private void ValidateNumber()
        => AddNotifications(
            ContractRequires
            .IsFalse(Number.IsEmpty(), Key, ADDRESS_NUMBER_CANNOT_BE_EMPTY_MESSAGE)
            .IsTrue(Number.IsNumeric(), Key, ADDRESS_NUMBER_IS_INVALID_MESSAGE)
            .IsLowerOrEqualsThan(Number.Length, 10, Key, ADDRESS_NUMBER_MAXIMUM_LENGTH_MESSAGE)
            );

    private void ValidateNeighborhood()
        => AddNotifications(
            ContractRequires
            .IsFalse(Neighborhood.IsEmpty(), Key, NEIGHBORHOOD_CANNOT_BE_EMPTY_MESSAGE)
            .IsGreaterOrEqualsThan(Neighborhood.Length, 3, Key, NEIGHBORHOOD_MINIMUM_LENGTH_MESSAGE)
            .IsLowerOrEqualsThan(Neighborhood.Length, 50, Key, NEIGHBORHOOD_MAXIMUM_LENGTH_MESSAGE)
          );

    private void ValidateCity()
      => AddNotifications(
          ContractRequires
          .IsFalse(City.IsEmpty(), Key, CITY_CANNOT_BE_EMPTY_MESSAGE)
          .IsGreaterOrEqualsThan(City.Length, 3, Key, CITY_MINIMUM_LENGTH_MESSAGE)
          .IsLowerOrEqualsThan(City.Length, 50, Key, CITY_MAXIMUM_LENGTH_MESSAGE)
        );

    private void ValidateComplement()
        => AddNotifications(
            ContractRequires
             .IsFalse(Complement.IsEmpty(), Key, COMPLEMENT_CANNOT_BE_EMPTY_MESSAGE)
             .IsGreaterOrEqualsThan(Complement!.Length, 3, Key, COMPLEMENT_MINIMUM_LENGTH_MESSAGE)
             .IsLowerOrEqualsThan(Complement!.Length, 50, Key, COMPLEMENT_MAXIMUM_LENGTH_MESSAGE)
            );
    #endregion

    public override string ToString()
    {
        return Complement is null
            ? $"{Street}, {Number}, {Neighborhood}, {City} - {State}"
            : $"{Street}, {Number}, {Complement} - {Neighborhood}, {City} - {State}";
    }
}