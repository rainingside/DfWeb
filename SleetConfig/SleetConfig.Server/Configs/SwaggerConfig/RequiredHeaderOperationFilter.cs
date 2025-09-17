using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using SleetConfig.Server.Configs.HttpContextConfig;
using SleetConfig.Server.Helper.HttpContextConfig;
using SleetHelper.Datetime;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Globalization;

namespace SleetConfig.Server.Configs.SwaggerConfig;

public class RequiredHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (operation.Parameters == null)
        {
            operation.Parameters = new List<OpenApiParameter>();
        }
        operation.Parameters.Add(new OpenApiParameter
        {
            In = ParameterLocation.Header,
            Name = HttpHeaderNames.Timetamp,
            Style = ParameterStyle.Simple,
            AllowEmptyValue = false,
            Required = true,
            Description = "时间戳。根据当前Utc时间生成的Unix时间戳。",
            Example = new OpenApiString(TimestampHelper.GetNowTimestamp(out _).ToString(CultureInfo.InvariantCulture)),
        });
        operation.Parameters.Add(new OpenApiParameter
        {
            In = ParameterLocation.Header,
            Name = HttpHeaderNames.Signature,
            Style = ParameterStyle.Simple,
            AllowEmptyValue = false,
            Required = true,
            Description = "消息签名。计算base64(SHA256(Url+Timestamp+消息体+DigestKey))，编码采用utf-8。",
            Example = new OpenApiString("+345gKiRY3TH05Um0YxIegV8s1qwxKzdVTJn8ywpj+g=")
        });
    }
}
