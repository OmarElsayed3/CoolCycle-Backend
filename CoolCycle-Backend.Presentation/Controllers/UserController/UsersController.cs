using CoolCycle_Backend.Application.Features.Identities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CoolCycle_Backend.Application.Features.Identities.Users.Login;
using CoolCycle_Backend.Application.Features.Identities.Users.Register;
using CoolCycle_Backend.Application.Features.Identities.Users.ResetPassword;
using CoolCycle_Backend.Application.Features.Identities.Users.ResetPasswordConfirm;
using CoolCycle_Backend.Application.Features.Identities.Users.ChangePassword;
using CoolCycle_Backend.Application.Features.Identities.Users.GetMe;
using CoolCycle_Backend.Application.Features.Identities.Users.UpdateUserProfileImage;
using CoolCycle_Backend.Application.Features.Identities.Users.GetUsers;
using CoolCycle_Backend.Application.Features.Identities.Users.ConfirmUserAccount;
using CoolCycle_Backend.Application.Features.Identities.Users.Delete;
using CoolCycle_Backend.Domain.Routing.BaseRouter;
using CoolCycle_Backend.Presentation.Extensions;
using CoolCycle_Backend.Domain.Shared;

namespace CoolCycle_Backend.Presentation.Controllers.UserController;

public class UsersController() : ApiBaseController
{
    // Authentication endpoints (no authorization required)
    [HttpPost(Router.UsersRouter.Login)]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand request)
    {
        Result<TokenResponseDto> result = await mediator.Send(request);
        return result.ToActionResult();
    }
    
    [HttpPost(Router.UsersRouter.Register)]
    public async Task<IActionResult> Register([FromForm] RegisterUserCommand request)
    {
        Result result = await mediator.Send(request);
        return result.ToActionResult();
    }

    [HttpPost(Router.UsersRouter.ResetPassword)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand request)
    {
        Result result = await mediator.Send(request);
        return result.ToActionResult();
    }

    [HttpPost(Router.UsersRouter.ResetPasswordConfirm)]
    public async Task<IActionResult> ResetPasswordConfirm([FromBody] ResetPasswordConfirmCommand request)
    {
        Result result = await mediator.Send(request);
        return result.ToActionResult();
    }

    [Authorize]
    [HttpGet(Router.UsersRouter.GetMe)]
    public async Task<IActionResult> GetMe()
    {
        Result<UserDto> result = await mediator.Send(new GetMeQuery());
        return result.ToActionResult();
    }
    
    [Authorize]
    [HttpPost(Router.UsersRouter.ChangePassword)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand request)
    {
        Result result = await mediator.Send(request);
        return result.ToActionResult();
    }

    [Authorize]
    [HttpPut(Router.UsersRouter.UpdateUserProfileImage)]
    public async Task<IActionResult> UpdateProfileImage([FromForm] UpdateUserProfileImageCommand request)
    {
        Result result = await mediator.Send(request);
        return result.ToActionResult();
    }
    
    [Authorize(Roles = "Admin")]
    [HttpGet(Router.UsersRouter.GetUsers)]
    public async Task<IActionResult> GetUsers([FromQuery] GetUsersQuery request)
    {
        Result<PaginatedResponse<UserDto>> result = await mediator.Send(request);
        return result.ToActionResult();
    }
    
    [Authorize(Roles = "Admin")]
    [HttpPost(Router.UsersRouter.ConfirmUserAccount)]
    public async Task<IActionResult> ConfirmUserAccount(Guid userId)
    {
        Result result = await mediator.Send(new ConfirmUserAccountCommand(userId));
        return result.ToActionResult();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete(Router.UsersRouter.DeleteUser)]
    public async Task<IActionResult> DeleteUser([FromRoute] Guid userId)
    {
        var result = await mediator.Send(new DeleteUserCommand(userId));
        return result.ToActionResult();
    }
}
