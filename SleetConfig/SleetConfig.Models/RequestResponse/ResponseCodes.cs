using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse;

public static class ResponseCodes
{
    public static readonly int Success = 0;
    /// <summary>
    /// 服务异常
    /// </summary>
    public static readonly int ServiceError = -1;
    /// <summary>
    /// Jwt认证失败
    /// </summary>
    public static readonly int JwtAuthenticationFailed = 1000;
}
