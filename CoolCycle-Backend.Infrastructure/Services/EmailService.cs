using System.Text.RegularExpressions;
using CoolCycle_Backend.Application.Abstractions.Services;
using CoolCycle_Backend.Domain.Email;
using HandlebarsDotNet;
using Infrastructure.Settings;
using MailKit.Net.Smtp;
using MimeKit;

namespace CoolCycle_Backend.Infrastructure.Services;

public class EmailService(
    MailSetting mailSetting,
    DataProtectionTokenProviderSetting dataProtectionTokenProviderSetting,
    ServerSetting serverSetting)
    : IEmailService
{
    public async Task SendEmailAsync(EmailModel emailModel, EmailSubject subject, HtmlTemplate htmlTemplate)
    {
        var message = await BuildMimeMessage(emailModel, subject, htmlTemplate);
        
        using var client = new SmtpClient();
        await client.ConnectAsync(mailSetting.SmtpServer, mailSetting.Port, MailKit.Security.SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(mailSetting.UserName, mailSetting.Password);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
    private async Task<MimeMessage> BuildMimeMessage(EmailModel emailModel, EmailSubject subject,
        HtmlTemplate htmlTemplate)
    {
        var message = new MimeMessage();
        
        message.From.Add(new MailboxAddress(mailSetting.Name, mailSetting.From));
        message.To.Add(new MailboxAddress(emailModel.ToName, emailModel.ToMail));
        message.Subject = SplitPascalCase(subject.ToString());
        
        string templateContent = await BuildTemplateAsync(htmlTemplate.ToString(), emailModel);
        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = templateContent
        };
        message.Body = bodyBuilder.ToMessageBody();
        
        return message;
    }

    private async Task<string> BuildTemplateAsync(string templateName, EmailModel model)
    {
        if (model is ConfirmEmailModel emailModel)
        {
            return await BuildConfirmEmailTemplateAsync(templateName, emailModel);
        }
        if (model is ResetPasswordModel resetPasswordModel)
        {
            return await BuildResetPasswordTemplateAsync(templateName, resetPasswordModel);
        }
        if (model is AccountApprovedModel accountApprovedModel)
        {
            return await BuildAccountApprovedTemplateAsync(templateName, accountApprovedModel);
        }
        if (model is AccountRejectedModel accountRejectedModel)
        {
            return await BuildAccountRejectedTemplateAsync(templateName, accountRejectedModel);
        }
        return string.Empty;
    }

    private async Task<string> BuildConfirmEmailTemplateAsync(string templateName, ConfirmEmailModel model)
    {
        model.RedirectUrl = serverSetting.FrontendBaseUrlForConfirmEmail;
        string templateContent = await GetTemplate(templateName);
        HandlebarsTemplate<object, object>? template = Handlebars.Compile(templateContent);

        string? htmlContent = template(model);

        return htmlContent;
    }

    private async Task<string> BuildResetPasswordTemplateAsync(string templateName, ResetPasswordModel model)
    {
        model.ExpiredInMinutes ??= dataProtectionTokenProviderSetting.ExpiresIn;
        string templateContent = await GetTemplate(templateName);
        HandlebarsTemplate<object, object>? template = Handlebars.Compile(templateContent);

        string? htmlContent = template(model);

        return htmlContent;
    }

    private async Task<string> BuildAccountApprovedTemplateAsync(string templateName, AccountApprovedModel model)
    {
        model.LoginUrl = serverSetting.FrontendBaseUrl;
        string templateContent = await GetTemplate(templateName);
        HandlebarsTemplate<object, object>? template = Handlebars.Compile(templateContent);

        string? htmlContent = template(model);

        return htmlContent;
    }

    private async Task<string> BuildAccountRejectedTemplateAsync(string templateName, AccountRejectedModel model)
    {
        model.SupportUrl = serverSetting.FrontendBaseUrl;
        string templateContent = await GetTemplate(templateName);
        HandlebarsTemplate<object, object>? template = Handlebars.Compile(templateContent);

        string? htmlContent = template(model);

        return htmlContent;
    }
    
    private async Task<string> GetTemplate(string templateName)
    {
        string? templatePath = Path.Combine(AppContext.BaseDirectory, "wwwroot", "HtmlTemplates", $"{templateName}.html");

        if (!File.Exists(templatePath))
        {
            // Fall back to the content root (useful when templates are not copied to the output folder).
            templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "HtmlTemplates", $"{templateName}.html");
        }

        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException($"Template {templateName} not found at {templatePath}.");
        }

        await using FileStream fileStream = new(templatePath, FileMode.Open);
        using StreamReader reader = new(fileStream);
        return await reader.ReadToEndAsync();
    }

    private static string SplitPascalCase(string input)
    {
        return Regex.Replace(input, "(?<!^)([A-Z])", " $1");
    }
}