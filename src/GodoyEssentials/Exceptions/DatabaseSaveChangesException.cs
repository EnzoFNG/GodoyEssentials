namespace GodoyEssentials.Exceptions;

public sealed class DatabaseSaveChangesException(string message = "An error ocurred while trying to save the changes in the database.") : Exception(message);