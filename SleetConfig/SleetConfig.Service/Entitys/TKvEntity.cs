using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service.Entitys;

public class TKvEntity
{
    protected TKvEntity() { }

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
    /// 命名空间Id
    /// </summary>
    public int NsId { get; set; }
    /// <summary>
    /// AppId
    /// </summary>
    public int? AppId { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string? Remarks { get; set; }

    /// <summary>
    /// 添加配置
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <param name="nsId"></param>
    /// <param name="appId"></param>
    /// <param name="remarks"></param>
    public TKvEntity(string key, string value, int nsId, int? appId, string? remarks = null)
    {
        Key = key;
        Value = value;
        NsId = nsId;
        Remarks = remarks;
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <param name="remarks"></param>
    public void Alter(string key, string value, string? remarks)
    {
        Key = key;
        Value = value;
        Remarks = remarks;
    }
}
