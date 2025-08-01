namespace GodoyEssentials.Extensions;

public static class NumberExtensions
{
    public static int ToInt32(this string text) => Convert.ToInt32(text);
    public static ushort ToUShort(this string text) => Convert.ToUInt16(text);
}