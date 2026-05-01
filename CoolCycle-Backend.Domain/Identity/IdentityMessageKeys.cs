namespace CoolCycle_Backend.Domain.Identity;

public static class IdentityMessageKeys
{
    public const string UserNotFound = "Usernotfound";
    public const string InvalidCredentials = "InvalidCredentials";
    public const string EmailNotConfirmed = "EmailNotConfirmed";
    public const string RoleNotFound = "RoleNotFound";
    public const string ClaimsNotFound = "ClaimsNotFound";
    public const string LockoutEnabled = "LockoutEnabled";
    public const string SignInError = "SignInError";
    public const string AdminCannotBeDeleted = "AdminCannotBeDeleted";
    public const string EmailAlreadyConfirmed = "EmailAlreadyConfirmed";
    public const string InvalidConfirmationCode = "InvalidConfirmationCode";
    public const string AccountPendingApproval = "AccountPendingApproval";
    public const string AccountAlreadyApproved = "AccountAlreadyApproved";
}
