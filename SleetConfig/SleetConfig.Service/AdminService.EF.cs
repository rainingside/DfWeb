using Microsoft.EntityFrameworkCore;
using SleetConfig.Service.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service;

/// <summary>
/// AdminService.Entity
/// </summary>
public partial class AdminService
{

    #region TAppEntity
    private async Task<TAppEntity?> GetAppEntity(int appId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TAppEntity>(p => p.AppId == appId, isNonCache, cancellationToken);
    }

    private async Task<TAppEntity?> GetAppEntity(string appName, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TAppEntity>(p => p.AppName == appName, isNonCache, cancellationToken);
    }

    private async Task<bool> IsAppEntityExist(int appId, CancellationToken cancellationToken = default)
    {
        return await AnyAsync<TAppEntity>(p => p.AppId == appId, cancellationToken);
    }

    private async Task<bool> IsAppEntityExist(string appName, int? exceptAppId, CancellationToken cancellationToken = default)
    {
        if (exceptAppId == null)
        {
            return await AnyAsync<TAppEntity>(p => p.AppName == appName, cancellationToken);
        }
        return await AnyAsync<TAppEntity>(p => p.AppName == appName && p.AppId != exceptAppId, cancellationToken);
    }

    private async Task<IList<TAppEntity>> GetAppEntitys(bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        var appEntitys = await EntityQuery<TAppEntity>(isNonCache, cancellationToken);
        appEntitys = appEntitys.OrderBy(p => p.AppName).ToList();
        return appEntitys;
    }
    #endregion

    #region TNameSpaceEntity
    private async Task<TNameSpaceEntity?> GetNameSpaceEntity(int nsId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TNameSpaceEntity>(p => p.NsId == nsId, isNonCache, cancellationToken);
    }
    private async Task<TNameSpaceEntity?> GetPublicNameSpaceEntity(int nsId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TNameSpaceEntity>(p => p.NsId == nsId && p.AppId == null, isNonCache, cancellationToken);
    }
    private async Task<TNameSpaceEntity?> GetPublicNameSpaceEntity(string nsName, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TNameSpaceEntity>(p => p.AppId == null && p.NsName == nsName, isNonCache, cancellationToken);
    }

    private async Task<bool> IsPublicNameSpaceEntityExist(string nsName, int? exceptNsId, CancellationToken cancellationToken = default)
    {
        if (exceptNsId == null)
        {
            return await AnyAsync<TNameSpaceEntity>(p => p.AppId == null && p.NsName == nsName, cancellationToken);
        }
        return await AnyAsync<TNameSpaceEntity>(p => p.AppId == null && p.NsName == nsName && p.NsId != exceptNsId, cancellationToken);
    }

    private async Task<TNameSpaceEntity?> GetAppNameSpaceEntity(int appId, int nsId, bool isNonCache, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TNameSpaceEntity>(p => p.AppId == appId && p.NsId == nsId, isNonCache, cancellationToken);
    }
    private async Task<TNameSpaceEntity?> GetAppNameSpaceEntity(int appId, string nsName, bool isNonCache, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TNameSpaceEntity>(p => p.AppId == appId && p.NsName == nsName, isNonCache, cancellationToken);
    }

    private async Task<bool> IsAppNameSpaceEntityExist(int appId, string nsName, int? exceptNsId, CancellationToken cancellationToken = default)
    {
        if (exceptNsId == null)
        {
            return await AnyAsync<TNameSpaceEntity>(p => p.AppId == appId && p.NsName == nsName, cancellationToken);
        }
        return await AnyAsync<TNameSpaceEntity>(p => p.AppId == appId && p.NsName == nsName && p.NsId != exceptNsId, cancellationToken);
    }

    private async Task<IList<TNameSpaceEntity>> GetPublicNameSpaceEntitys(bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        var nsEntitys = await EntityQuery<TNameSpaceEntity>(p => p.AppId == null, isNonCache, cancellationToken);
        nsEntitys = nsEntitys.OrderBy(p => p.NsName).ToList();
        return nsEntitys;
    }
    private async Task<IList<TNameSpaceEntity>> GetAppNameSpaceEntitysInheritPublicNameSpace(int inheritNsId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        var nsEntitys = await EntityQuery<TNameSpaceEntity>(p => p.AppId == null && p.InheritNsId == inheritNsId, isNonCache, cancellationToken);
        nsEntitys = nsEntitys.OrderBy(p => p.NsName).ToList();
        return nsEntitys;
    }
    private async Task<IList<TNameSpaceEntity>> GetAppNameSpaceEntitys(int appId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await EntityQuery<TNameSpaceEntity>(p => p.AppId == appId, isNonCache, cancellationToken);
    }
    private async Task<IList<(TNameSpaceEntity nsEntity, TNameSpaceEntity? inheritNsEntity)>> GetAppNameSpaceEntitys(int appId, CancellationToken cancellationToken = default)
    {
        IList<(TNameSpaceEntity nsEntity, TNameSpaceEntity? inheritNsEntity)> result = new List<(TNameSpaceEntity nsEntity, TNameSpaceEntity? inheritNsEntity)> { };
        var query = _DbSet.Set<TNameSpaceEntity>().AsNoTracking().Where(p => p.AppId == appId);
        var queryResult = await (from a in query
                                 join b in _DbSet.Set<TNameSpaceEntity>().AsNoTracking() on a.InheritNsId equals b.NsId into b1
                                 from b2 in b1.DefaultIfEmpty()
                                 select new
                                 {
                                     nsEntity = a,
                                     inheritNsEntity = b2
                                 }).ToListAsync(cancellationToken);
        foreach (var item in queryResult)
        {
            result.Add((item.nsEntity, item.inheritNsEntity));
        }
        return result;
    }
    #endregion

    #region TKvEntity
    private async Task<TKvEntity?> GetKvEntity(int kvId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TKvEntity>(p => p.KvId == kvId, isNonCache, cancellationToken);
    }
    private async Task<TKvEntity?> GetKvEntity(int nsId, string key, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TKvEntity>(p => p.NsId == nsId && p.Key == key, isNonCache, cancellationToken);
    }
    private async Task<bool> IsKvEntityExist(int nsId, string key, int? exceptKvId, CancellationToken cancellationToken = default)
    {
        if (exceptKvId == null)
        {
            return await AnyAsync<TKvEntity>(p => p.NsId == nsId && p.Key == key, cancellationToken);
        }
        return await AnyAsync<TKvEntity>(p => p.NsId == nsId && p.Key == key && p.KvId != exceptKvId, cancellationToken);
    }

    private async Task<IList<TKvEntity>> GetNameSpaceKvEntitys(int nsId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await EntityQuery<TKvEntity>(p => p.NsId == nsId, isNonCache, cancellationToken);
    }

    private async Task<IList<TKvEntity>> GetPublicNameSpaceKvEntitys(CancellationToken cancellationToken = default)
    {
        var query = from a in _DbSet.Set<TNameSpaceEntity>().AsNoTracking().Where(p => p.AppId == null)
                    join b in _DbSet.Set<TKvEntity>() on a.NsId equals b.NsId
                    select b;
        return await query.ToListAsync(cancellationToken);
    }
    private async Task<IList<TKvEntity>> GetPublicNameSpaceKvEntitys(int nsId, CancellationToken cancellationToken = default)
    {
        var query = from a in _DbSet.Set<TNameSpaceEntity>().AsNoTracking().Where(p => p.NsId == nsId && p.AppId == null)
                    join b in _DbSet.Set<TKvEntity>() on a.NsId equals b.NsId
                    select b;
        return await query.ToListAsync(cancellationToken);
    }

    private async Task<IList<TKvEntity>> GetAppKvEntitys(int appId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await EntityQuery<TKvEntity>(p => p.AppId == appId, isNonCache, cancellationToken);
    }
    private async Task<(IList<TKvEntity> appKvEntitys, IList<TKvEntity> inheritKvEntitys)> GetAppKvEntitys(int appId, CancellationToken cancellationToken = default)
    {
        var query = _DbSet.Set<TNameSpaceEntity>().AsNoTracking().Where(p => p.AppId == appId);

        var appKvEntitys = await (from a in query
                                  join b in _DbSet.Set<TKvEntity>() on a.NsId equals b.NsId
                                  select b
                            ).ToListAsync(cancellationToken);
        var inheritKvEntitys = await (from a in query.Where(p => p.InheritNsId != null)
                                      join b in _DbSet.Set<TKvEntity>() on a.InheritNsId equals b.NsId
                                      select b
                               ).ToListAsync(cancellationToken);
        return (appKvEntitys, inheritKvEntitys);
    }

    private async Task<(IList<TKvEntity> appKvEntitys, IList<TKvEntity> inheritKvEntitys)> GetAppKvEntitys(int appId, int nsId, CancellationToken cancellationToken = default)
    {
        var query = _DbSet.Set<TNameSpaceEntity>().AsNoTracking().Where(p => p.AppId == appId && p.NsId == nsId);

        var appKvEntitys = await (from a in query
                                  join b in _DbSet.Set<TKvEntity>() on a.NsId equals b.NsId
                                  select b
                           ).ToListAsync(cancellationToken);
        var inheritKvEntitys = await (from a in query.Where(p => p.InheritNsId != null)
                                      join b in _DbSet.Set<TKvEntity>() on a.InheritNsId equals b.NsId
                                      select b
                               ).ToListAsync(cancellationToken);
        return (appKvEntitys, inheritKvEntitys);
    }
    #endregion
}
