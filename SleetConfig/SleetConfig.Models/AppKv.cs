using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Models;

public class AppKv
{
    /// <summary>
    /// 主键Id
    /// </summary>
    public int KvId { get; set; }
    /// <summary>
    /// Key
    /// </summary>
    public string Key { get; set; }
    /// <summary>
    /// Value
    /// </summary>
    public string Value { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remarks { get; set; }
    /// <summary>
    /// 命名空间Id
    /// </summary>
    public int NsId { get; set; }
    /// <summary>
    /// 命名空间名称
    /// </summary>
    public string NsName { get; set; }
}
