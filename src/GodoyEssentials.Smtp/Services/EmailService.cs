using GodoyEssentials.Smtp.Configurations;
using GodoyEssentials.Smtp.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using MimeKit.Text;

namespace GodoyEssentials.Smtp.Services;

public sealed class EmailService(IOptions<SmtpClientSettings> smtpSettings) : IEmailService
{
    public async Task SendEmailAsync(BaseEmailModel emailModel, CancellationToken cancellationToken = default)
    {
        var email = new MimeMessage();

        foreach (var reciever in emailModel.Recievers.Split(';'))
        {
            if (string.IsNullOrEmpty(reciever)) continue;
            email.To.Add(new MailboxAddress("Receiver", reciever));
        }

        email.From.Add(new MailboxAddress("EvoFootz - NoReply", smtpSettings.Value.EmailAddress));

        email.Subject = emailModel.Subject;

        email.Body = new TextPart(TextFormat.Html)
        {
            Text = emailModel.Body
        };

        using var client = new SmtpClient();
        try
        {
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;

            await client.ConnectAsync(smtpSettings.Value.Smtp, smtpSettings.Value.Port, SecureSocketOptions.StartTls, cancellationToken);
            await client.AuthenticateAsync(smtpSettings.Value.EmailAddress, smtpSettings.Value.EmailPassword, cancellationToken);
            await client.SendAsync(email, cancellationToken);
        }
        catch (Exception)
        {
            throw;
        }
        finally
        {
            await client.DisconnectAsync(true, cancellationToken);
        }
    }
}