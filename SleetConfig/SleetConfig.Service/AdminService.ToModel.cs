using SleetConfig.Models;
using SleetConfig.Service.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service;

/// <summary>
/// AdminService.ToModel
/// </summary>
public partial class AdminService
{
    #region App
    private App ToApp(TAppEntity appEntity)
    {
        return new App
        {
            AppId = appEntity.AppId,
            AppName = appEntity.AppName
        };
    }

    private IList<App> ToApps(IList<TAppEntity> appEntitys)
    {
        IList<App> apps = new List<App>();
        foreach (var item in appEntitys)
        {
            apps.Add(ToApp(item));
        }
        return apps;
    }
    #endregion

    #region NameSpace
    private AppNameSpace ToAppNameSpace(TNameSpaceEntity nsEntity, TNameSpaceEntity? inheritNsEntity = null)
    {
        return new AppNameSpace
        {
            NsId = nsEntity.NsId,
            NsName = nsEntity.NsName,
            AppId = nsEntity.AppId,
            InheritNsId = nsEntity.InheritNsId,
            InheritNsName = inheritNsEntity?.NsName
        };
    }

    private IList<AppNameSpace> ToPublicNameSpaces(IList<TNameSpaceEntity> publicNsEntitys)
    {
        IList<AppNameSpace> appNameSpaces = new List<AppNameSpace>();
        foreach (var item in publicNsEntitys)
        {
            appNameSpaces.Add(ToAppNameSpace(item));
        }
        return appNameSpaces;
    }

    private IList<AppNameSpace> ToAppNameSpaces(IList<(TNameSpaceEntity nsEntity, TNameSpaceEntity? inheritNsEntity)> appNameSpaceEntitys)
    {
        IList<AppNameSpace> appNameSpaces = new List<AppNameSpace>();
        foreach (var item in appNameSpaceEntitys)
        {
            appNameSpaces.Add(ToAppNameSpace(item.nsEntity, item.inheritNsEntity));
        }
        return appNameSpaces;
    }
    #endregion

    #region Kv
    private AppKv ToAppKv(TKvEntity kvEntity, TNameSpaceEntity nsEntity)
    {
        return new AppKv
        {
            KvId = kvEntity.KvId,
            Key = kvEntity.Key,
            Value = kvEntity.Value,
            Remarks = kvEntity.Remarks,
            NsId = nsEntity.NsId,
            NsName = nsEntity.NsName
        };
    }

    private IList<AppKv> ToPublicNameSpaceAppKvs(IList<TNameSpaceEntity> nsEntitys, IList<TKvEntity> kvEntitys)
    {
        IList<AppKv> appKvs = new List<AppKv>();

        foreach (var item in nsEntitys)
        {
            foreach (var kvItem in kvEntitys.Where(p => p.NsId == item.NsId))
            {
                appKvs.Add(ToAppKv(kvItem, item));
            }
        }

        appKvs = appKvs.OrderBy(p => p.NsName).OrderBy(p => p.Key).ToList();
        return appKvs;
    }

    private IList<AppKv> ToPublicNameSpaceAppKvs(TNameSpaceEntity nsEntity, IList<TKvEntity> kvEntitys)
    {
        IList<AppKv> appKvs = new List<AppKv>();

        foreach (var item in kvEntitys)
        {
            appKvs.Add(ToAppKv(item, nsEntity));
        }

        appKvs = appKvs.OrderBy(p => p.Key).ToList();
        return appKvs;
    }

    private IList<AppKv> ToAppKvs(IList<(TNameSpaceEntity nsEntity, TNameSpaceEntity? inheritNsEntity)> appNsEntitys, IList<TKvEntity> appKvEntitys, IList<TKvEntity> inheritKvEntitys)
    {
        IList<AppKv> appKvs = new List<AppKv>();

        foreach (var item in appNsEntitys)
        {
            var nameSpaceKvs = appKvEntitys.Where(p => p.NsId == item.nsEntity.NsId).ToList();//app命名空间kv
            foreach (var kvItem in nameSpaceKvs)
            {
                appKvs.Add(ToAppKv(kvItem, item.nsEntity));
            }
            if (item.inheritNsEntity != null)//继承的公共命名空间kv
            {
                var inheritNameSpaceKvs = inheritKvEntitys.Where(p => p.NsId == item.inheritNsEntity.NsId).ToList();
                foreach (var kvItem in inheritKvEntitys)
                {
                    if (!nameSpaceKvs.Any(p => p.Key == kvItem.Key))
                    {
                        appKvs.Add(ToAppKv(kvItem, item.nsEntity));
                    }
                }
            }
        }

        appKvs = appKvs.OrderBy(p => p.NsName).OrderBy(p => p.Key).ToList();
        return appKvs;
    }

    private IList<AppKv> ToAppKvs(TNameSpaceEntity nsEntity, IList<TKvEntity> appKvEntitys, IList<TKvEntity> inheritKvEntitys)
    {
        IList<AppKv> appKvs = new List<AppKv>();

        foreach(var kvItem in appKvEntitys)
        {
            appKvs.Add(ToAppKv(kvItem, nsEntity));
        }
        foreach(var kvItem in inheritKvEntitys)
        {
            if( ! appKvEntitys.Any(p=>p.Key == kvItem.Key))
            {
                appKvs.Add(ToAppKv(kvItem, nsEntity));
            }
        }

        appKvs = appKvs.OrderBy(p => p.Key).ToList();
        return appKvs;
    }
    #endregion
}
