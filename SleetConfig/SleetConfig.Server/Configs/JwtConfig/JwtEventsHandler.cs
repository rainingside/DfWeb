using Microsoft.AspNetCore.Authentication.JwtBearer;
using SleetConfig.Models;
using System.Text.Json;
using SleetConfig.Server.Helper.HttpContextConfig;
using SleetGeneral.RequestResponse;
using SleetConfig.Models.RequestResponse;
using SleetConfig.Server.Configs.HttpContextConfig;

namespace SleetConfig.Server.Configs.JwtConfig;

public class JwtEventsHandler
{

    public JwtEventsHandler() { }

    public JwtBearerEvents CreateJwtBearerEvents()
    {
        return new JwtBearerEvents { 
            //OnMessageReceived = OnMessageReceived
            OnTokenValidated = OnTokenValidated,
            OnAuthenticationFailed = OnAuthenticationFailed,
            OnChallenge = OnChallenge,
        };
    }

    /// <summary>
    /// 认证通过后
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    private async Task OnTokenValidated(TokenValidatedContext context)
    {
        var userId = context.Principal!.FindFirst(JwtTokenClaimTypes.UserId)!.Value;
        context.HttpContext.Items[HttpContextItemsKey.UserId] = userId;
        await Task.CompletedTask;
    }

    public Task OnAuthenticationFailed(AuthenticationFailedContext context)
    {
        //只记录日志 处理其他逻辑等
        return Task.CompletedTask;
    }

    /// <summary>
    /// OnAuthenticationFailed 触发验证失败后 要求其重新认证时触发
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    private async Task OnChallenge(JwtBearerChallengeContext context)
    {
        context.HandleResponse();//跳过默认处理 否则会返回其他http错误 不会返回自定义的错误(200 正常)
        var error = RrInterfaceExtensions.Fail(ResponseCodes.JwtAuthenticationFailed, "认证失败");
        await context.HttpContext.WriteResult(error);
    }

}
