namespace GodoyEssentials.Smtp.Models;

public abstract record BaseEmailModel(
    string Recievers,
    string Subject,
    string Body);