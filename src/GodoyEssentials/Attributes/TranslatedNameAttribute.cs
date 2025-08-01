namespace GodoyEssentials.Attributes;

[AttributeUsage(validOn: AttributeTargets.Class, Inherited = false)]
public class TranslatedNameAttribute(string translatedName) : Attribute
{
    public string TranslatedName { get; } = translatedName;
}