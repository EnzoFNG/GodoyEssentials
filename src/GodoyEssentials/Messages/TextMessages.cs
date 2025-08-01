namespace GodoyEssentials.Messages;

public static class TextMessages
{
    public static string TEXT_CANNOT_BE_EMPTY_MESSAGE(string property) => $"O campo {property.ToLower()} não pode estar vazio.";
    public static string TEXT_MINIMUM_LENGTH_MESSAGE(string property, uint length) => $"O campo {property.ToLower()} deve conter mais de {length} caracteres.";
    public static string TEXT_MAXIMUM_LENGTH_MESSAGE(string property, uint length) => $"O campo {property.ToLower()} deve conter menos de {length} caracteres.";
}