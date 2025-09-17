using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SleetConfig.IService;
using SleetConfig.Models;
using SleetConfig.Models.RequestResponse;
using SleetConfig.Server.Configs.JwtConfig;
using SleetGeneral.RequestResponse;

namespace SleetConfig.Server.Controllers;

[Route("api/[controller]/[action]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly JwtConfigHelper _jwtHelper;

    public AuthenticationController(IUserService userService, JwtConfigHelper jwtHelper)
    {
        _userService = userService;
        _jwtHelper = jwtHelper;
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<RrInterface<bool>>> CheckSystemFirstUse(CheckSystemFirstUseRequest request)
    {
        var rrCheckFirstUser = await _userService.CheckSystemFirstUse();
        if (!rrCheckFirstUser.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<bool>(rrCheckFirstUser.Error!.Message);
        }
        return RrInterfaceExtensions.Success(rrCheckFirstUser.Result);
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<RrInterface<int>>> SystemInit(SystemInitRequest request)
    {
        var rrCheckFirstUser = await _userService.CheckSystemFirstUse();
        if( ! rrCheckFirstUser.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrCheckFirstUser.Error!.Message);
        }
        if( ! rrCheckFirstUser.Result)
        {
            return RrInterfaceExtensions.Fail("系统已初始化 登录后即可使用");
        }

        var rrCreateAdmin = await _userService.CreateAdminUser(request.UserCode, request.Password);
        if( ! rrCreateAdmin.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrCreateAdmin.Error!.Message);
        }

        return RrInterfaceExtensions.Success();
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<ActionResult<RrInterface<LoginUser>>> Login(LoginRequest request)
    {
        var rrVerify = await _userService.VerifyLoginUser(request.UserCode, request.Password);
        if( ! rrVerify.IsSuccess())
        {
            return RrInterfaceExtensions.Fail<LoginUser>(rrVerify.Error!.Message);
        }

        var user = rrVerify.Result!;
        var token = _jwtHelper.CreateToken(user.UserId);
        user.Token = token;

        return RrInterfaceExtensions.Success(user);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<int>>> AlterUserCode(AlterUserCodeReuqest request)
    {
        var rrAlter = await _userService.AlterUserCode(request.UserId, request.NewUserCode);
        if(!rrAlter.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrAlter.Error!.Message);
        }
        return RrInterfaceExtensions.Success();
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RrInterface<int>>> ResetPassword(ResetPasswordReuqest request)
    {
        var rrAlter = await _userService.ResetPassword(request.UserId, request.OldPassword, request.NewPassword);
        if (!rrAlter.IsSuccess())
        {
            return RrInterfaceExtensions.Fail(rrAlter.Error!.Message);
        }
        return RrInterfaceExtensions.Success();
    }
}
