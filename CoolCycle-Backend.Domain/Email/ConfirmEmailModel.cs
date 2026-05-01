namespace CoolCycle_Backend.Domain.Email;

public record ConfirmEmailModel(
    string ToName,
    string ToMail,
    string Token)
    : EmailModel(ToName, ToMail, HtmlTemplate.ConfirmEmail)
{
    public string? RedirectUrl { get; set; }
}

