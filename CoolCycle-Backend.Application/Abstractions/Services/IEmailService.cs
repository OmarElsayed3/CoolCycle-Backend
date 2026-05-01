using CoolCycle_Backend.Domain.Email;

namespace CoolCycle_Backend.Application.Abstractions.Services;

public interface IEmailService
{
    Task SendEmailAsync(EmailModel emailModel, EmailSubject subject, HtmlTemplate htmlTemplate);
}
