namespace GodoyEssentials.Extensions;

public static class DoubleExtensions
{
    public static bool IsBetween(this double value, double minValue, double maxValue)
       => value >= minValue && value <= maxValue;

    public static string ToStringWithDots(this double value)
       => value.ToString().Replace(",", ".");
}