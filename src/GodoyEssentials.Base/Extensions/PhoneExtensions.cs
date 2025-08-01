using GodoyEssentials.Api.Extensions;
using GodoyEssentials.Base.ValueObjects;

namespace GodoyEssentials.Base.Extensions;

public static class PhoneExtensions
{
    public static string GetFormatNumber(this Phone phone)
    {
        var phoneNumber = phone.Number;
        var cleaned = phoneNumber.GetCleanNumber();

        if (cleaned.Length == 13)
            return FormatThirteenDigitPhoneNumber().Replace(phoneNumber, "($1) $2-$3");
        else if (cleaned.Length == 11)
            return FormatElevenDigitPhoneNumber().Replace(phoneNumber, "($1) $2-$3");
        else if (cleaned.Length == 10)
            return FormatTenDigitPhoneNumber().Replace(phoneNumber, "($1) $2-$3");

        return phoneNumber;
    }
}