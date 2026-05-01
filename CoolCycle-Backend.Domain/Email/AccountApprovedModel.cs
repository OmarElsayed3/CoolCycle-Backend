namespace CoolCycle_Backend.Domain.Email;

public record AccountApprovedModel(
    string ToName,
    string ToMail)
    : EmailModel(ToName, ToMail, HtmlTemplate.AccountApproved)
{
    public string? LoginUrl { get; set; }
}

