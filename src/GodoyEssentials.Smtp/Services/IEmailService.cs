using GodoyEssentials.Api.IoC;
using GodoyEssentials.Smtp.Models;

namespace GodoyEssentials.Smtp.Services;

public interface IEmailService : ISingletonService
{
    Task SendEmailAsync(BaseEmailModel emailModel, CancellationToken cancellationToken = default);
}