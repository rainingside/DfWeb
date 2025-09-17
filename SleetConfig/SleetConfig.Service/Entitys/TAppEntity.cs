using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service.Entitys;

public class TAppEntity
{
    protected TAppEntity() { }

    /// <summary>
    /// 主键 AppId
    /// </summary>
    public int AppId { get; set; }
    /// <summary>
    /// AppName
    /// </summary>
    public string AppName { get; set; }


    public TAppEntity(string appName)
    {
        AppName = appName;
    }

    public void Alter(string appName)
    {
        AppName = appName;
    }
}
