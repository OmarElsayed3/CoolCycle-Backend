namespace CoolCycle_Backend.Domain.Identity;

public class UserCode
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresIn { get; set; }
    public CodeUsageType UsageType { get; set; }
    public DateTime CreatedOnUtc { get; set; }
}

public enum CodeUsageType
{
    Token = 0,
    Code = 1
}

