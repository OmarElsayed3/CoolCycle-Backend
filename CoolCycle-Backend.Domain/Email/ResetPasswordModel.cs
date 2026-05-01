namespace CoolCycle_Backend.Domain.Email;

public record ResetPasswordModel(
    string ToName,
    string ToMail,
    string Code)
    : EmailModel(ToName, ToMail, HtmlTemplate.ResetPassword)
{
    public int? ExpiredInMinutes { get; set; }
}
