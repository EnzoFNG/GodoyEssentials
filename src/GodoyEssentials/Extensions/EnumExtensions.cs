using System.ComponentModel;

namespace GodoyEssentials.Extensions;

public static class EnumExtensions
{
    public static List<string> EnumFlagsToList(Enum flagsEnum)
    {
        return Enum.GetValues(flagsEnum.GetType())
            .Cast<Enum>()
            .Where(value => flagsEnum.HasFlag(value) && Convert.ToInt32(value) != 0)
            .Select(value => value.ToString())
            .ToList();
    }

    public static List<TEnum> ListAllOptions<TEnum>()
    {
        return Enum.GetValues(typeof(TEnum))
            .Cast<TEnum>()
            .ToList();
    }

    public static string GetDescription(this Enum value)
    {
        var field = value.GetType().GetField(value.ToString());

        var attribute = field?.GetCustomAttributes(typeof(DescriptionAttribute), false)
                            .FirstOrDefault() as DescriptionAttribute;

        return attribute?.Description ?? value.ToString();
    }
}