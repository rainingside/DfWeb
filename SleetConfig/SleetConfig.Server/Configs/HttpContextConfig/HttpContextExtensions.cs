using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;
using SleetGeneral.RequestResponse;
using System.Text.Json;

namespace SleetConfig.Server.Configs.HttpContextConfig;

public static class HttpContextExtensions
{
    public static async Task WriteResult<T>(this HttpContext httpContext, RrInterface<T> rr)
    {
        httpContext.Response.StatusCode = 200;//返回请求正常
        var jsonSerializerOptions = httpContext.RequestServices.GetRequiredService<JsonSerializerOptions>();
        await httpContext.Response.WriteAsJsonAsync(rr, jsonSerializerOptions, "application/json; charset=utf-8");

        //这么写获取到的还是默认的
        //var jsonOptions = httpContext.RequestServices.GetRequiredService<IOptions<JsonOptions>>();
        //return jsonOptions.Value.JsonSerializerOptions;
    }
}
