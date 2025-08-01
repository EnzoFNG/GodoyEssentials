namespace GodoyEssentials.Smtp.Configurations;

public class SmtpClientSettings
{
    public string EmailAddress { get; set; } = string.Empty;
    public string EmailPassword { get; set; } = string.Empty;
    public string Smtp { get; set; } = string.Empty;
    public int Port { get; set; }
}