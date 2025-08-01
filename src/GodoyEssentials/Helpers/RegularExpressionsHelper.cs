using System.Text.RegularExpressions;

namespace GodoyEssentials.Api.Helpers;

public static partial class RegularExpressionsHelper
{
    [GeneratedRegex(@"[^\w\d\s]")]
    public static partial Regex ExceptLettersAndNumbersRegex();

    [GeneratedRegex(@"\p{Cs}")]
    public static partial Regex ExceptEmotesRegex();

    [GeneratedRegex(@"(\+?55\s?)?(\(?\d{2}\)?\s?)?\d{4,5}-?\d{4}", RegexOptions.Compiled)]
    public static partial Regex PhoneNumberRegex();

    [GeneratedRegex(@"(\55)(\d{2})(\d{5})(\d{4})", RegexOptions.Compiled)]
    public static partial Regex FormatThirteenDigitPhoneNumber();

    [GeneratedRegex(@"(\d{2})(\d{5})(\d{4})", RegexOptions.Compiled)]
    public static partial Regex FormatElevenDigitPhoneNumber();

    [GeneratedRegex(@"(\d{2})(\d{4})(\d{4})", RegexOptions.Compiled)]
    public static partial Regex FormatTenDigitPhoneNumber();

    [GeneratedRegex(@"(\d{3})(\d{3})(\d{3})(\d{2})", RegexOptions.Compiled)]
    public static partial Regex FormatCpfNumber();

    [GeneratedRegex(@"(\d{2})(\d{3})(\d{3})(\d{4})(\d{2})", RegexOptions.Compiled)]
    public static partial Regex FormatCnpjNumber();
}