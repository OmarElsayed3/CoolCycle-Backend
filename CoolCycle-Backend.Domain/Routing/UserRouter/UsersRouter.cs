namespace CoolCycle_Backend.Domain.Routing.BaseRouter;

public partial class Router
{
    public partial class UsersRouter
    {
        private const string Root = Rule + "users";
        
        // Authentication endpoints
        public const string Login = Root + "/login";
        public const string Register = Root + "/register";
        
        // Email confirmation
        public const string ConfirmEmail = Root + "/confirm-email";
        
        // Password management
        public const string ChangePassword = Root + "/change-password";
        public const string ResetPassword = Root + "/reset-password";
        public const string ResetPasswordConfirm = Root + "/reset-password-confirm";
        
        // User management
        public const string GetMe = Root + "/me";
        public const string GetUsers = Root + "/get";
        public const string UpdateUser = Root + "/{userId}";
        public const string UpdateUserProfileImage = Root + "/profile-image";
        public const string UpdateMe = Root + "/profile-update";
        public const string UpdateUserRoles = Root + "/{userId}/roles";
        public const string GetUserRoles = Root + "/{userId}/roles";
        public const string SetUserLockout = Root + "/{userId}/lockout";
        public const string ConfirmUserAccount = Root + "/{userId}/confirm-account";
        public const string DeleteUser = Root + "/{userId}";
        
    }
}
