using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service.Entitys;

public class TNameSpaceEntity
{
    protected TNameSpaceEntity() { }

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
    /// 新建公共命名空间
    /// </summary>
    /// <param name="NsName"></param>
    public TNameSpaceEntity(string nsName)
    {
        NsName = nsName;
    }
    /// <summary>
    /// 新建app命名空间
    /// </summary>
    /// <param name="appId"></param>
    /// <param name="nsName"></param>
    /// <param name="inheritNsId">继承于公共命名空间id</param>
    public TNameSpaceEntity(int appId, string nsName, int? inheritNsId = null)
    {
        AppId = appId;
        NsName = nsName;
        InheritNsId = inheritNsId;
    }

    /// <summary>
    /// 修改
    /// </summary>
    /// <param name="nsName"></param>
    public void Alter(string nsName, int? inheritNsId)
    {
        NsName = nsName;
        InheritNsId = inheritNsId;
    }

    public void ClearInheritPublicNameSpace()
    {
        InheritNsId = null;
    }

    /// <summary>
    /// 是否公共命名空间
    /// </summary>
    /// <returns></returns>
    public bool IsPublicNameSpace() => AppId == null;
    /// <summary>
    /// 是否继承于公共命名空间
    /// </summary>
    /// <returns></returns>
    public bool IsInheritPublicNameSpace() => !IsPublicNameSpace() && InheritNsId != null;
}
