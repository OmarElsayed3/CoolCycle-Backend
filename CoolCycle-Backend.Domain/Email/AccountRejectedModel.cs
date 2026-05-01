namespace CoolCycle_Backend.Domain.Email;

public record AccountRejectedModel(
    string ToName,
    string ToMail)
    : EmailModel(ToName, ToMail, HtmlTemplate.AccountRejected)
{
    public string? SupportUrl { get; set; }
}

