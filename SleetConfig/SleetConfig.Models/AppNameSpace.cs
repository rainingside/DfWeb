using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models;

public class AppNameSpace
{
    /// <summary>
    /// 命名空间Id
    /// </summary>
    public int NsId { get; set; }
    /// <summary>
    /// 命名空间名称
    /// </summary>
    public string NsName { get; set; }
    /// <summary>
    /// AppId null-公共命名空间
    /// </summary>
    public int? AppId { get; set; }
    /// <summary>
    /// 继承公共命名空间Id
    /// </summary>
    public int? InheritNsId { get; set; }
    /// <summary>
    /// 继承公共命名空间名称
    /// </summary>
    public string? InheritNsName { get; set; }
}
