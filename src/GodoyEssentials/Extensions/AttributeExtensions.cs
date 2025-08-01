using GodoyEssentials.Attributes;
using System.Reflection;

namespace GodoyEssentials.Extensions;

public static class AttributeExtensions
{
    public static string GetTranslatedName<T>(this T? _)
        where T : class
    {
        var type = typeof(T);

        var attribute = type.GetCustomAttribute<TranslatedNameAttribute>();

        return attribute?.TranslatedName ?? nameof(T);
    }

    public static string GetTranslatedName<T>()
        where T : class
    {
        var type = typeof(T);

        var attribute = type.GetCustomAttribute<TranslatedNameAttribute>();

        return attribute?.TranslatedName ?? nameof(T);
    }
}