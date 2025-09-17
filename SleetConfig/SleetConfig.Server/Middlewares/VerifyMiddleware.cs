using SleetConfig.Server.Configs.HttpContextConfig;
using SleetConfig.Server.Configs.SecurityConfig;
using SleetHelper.Security.Hash;
using System.Text.Json;
using System.Text;
using SleetGeneral.RequestResponse;
using SleetConfig.Server.Helper.HttpContextConfig;

namespace SleetConfig.Server.Middlewares;

public class VerifyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger _logger;
    private readonly SecurityOptions _securityOptions;
    private readonly Sha256HashHelper _sha256HashHelper;

    public VerifyMiddleware(IServiceProvider serviceProvider, RequestDelegate next, ILogger<VerifyMiddleware> logger, SecurityOptions securityOptions, Sha256HashHelper sha256HashHelper)
    {
        _next = next;
        _logger = logger;
        _securityOptions = securityOptions;
        _sha256HashHelper = sha256HashHelper;
    }

    /// <summary>
    /// 执行中间件
    /// </summary>
    /// <param name="httpContext"></param>
    /// <returns></returns>
    public async Task Invoke(HttpContext httpContext)
    {
        var path = httpContext.Request.Path.ToString();
        var timestamp = httpContext.Request.Headers[HttpHeaderNames.Timetamp].ToString();
        var signature = httpContext.Request.Headers[HttpHeaderNames.Signature].ToString();

        string? body;
        // 缓存请求体流
        httpContext.Request.EnableBuffering();
        // 读取请求 body
        using (var reader = new StreamReader(httpContext.Request.Body, Encoding.UTF8, leaveOpen: true))
        {
            body = await reader.ReadToEndAsync();
            // 重新设置请求 body 流，确保后续中间件和控制器能继续读取请求体
            httpContext.Request.Body.Position = 0;
        }

        if (!VerifySignature(path, timestamp, body, signature))
        {
            var error = RrInterfaceExtensions.Fail("签名验证失败");
            await httpContext.WriteResult(error);
            return;
        }

        await _next.Invoke(httpContext);
    }

    public bool VerifySignature(string path, string timestamp, string body, string signature)
    {
        var plaintext = $"{path}_{timestamp}_{body}_{_securityOptions.SignatureKey}";
        var hash = _sha256HashHelper.Hash(plaintext);
        return hash == signature;
    }
}
