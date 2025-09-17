using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models.RequestResponse;

public class SystemInitRequest : Request
{
    /// <summary>
    /// 账号
    /// </summary>
    public string UserCode { get; set; }
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; }
}
