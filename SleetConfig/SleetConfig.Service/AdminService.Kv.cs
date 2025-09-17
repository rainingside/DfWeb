using SleetConfig.Models;
using SleetConfig.Service.Entitys;
using SleetGeneral.RequestResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service;

/// <summary>
/// AdminService.Kv
/// </summary>
public partial class AdminService
{
    public async Task<Rr<IList<AppKv>>> GetPublicNameSpaceKvs(int? nsId, CancellationToken cancellationToken = default)
    {
        if(nsId == null)
        {
            return await GetAllPublicNameSpaceKvs(cancellationToken);
        }
        return await GetOnePublicNameSpaceKvs(nsId.Value, cancellationToken);
    }
    private async Task<Rr<IList<AppKv>>> GetAllPublicNameSpaceKvs(CancellationToken cancellationToken = default)
    {
        var nsEntitys = await GetPublicNameSpaceEntitys(true, cancellationToken);
        var kvEntitys = await GetPublicNameSpaceKvEntitys(cancellationToken);
        var kvs = ToPublicNameSpaceAppKvs(nsEntitys, kvEntitys);
        return RrExtensions.Success(kvs);
    }
    private async Task<Rr<IList<AppKv>>> GetOnePublicNameSpaceKvs(int nsId, CancellationToken cancellationToken = default)
    {
        var nsEntity = await GetPublicNameSpaceEntity(nsId, true, cancellationToken);
        if (nsEntity == null)
        {
            return RrExtensions.Fail<IList<AppKv>>("公共命名空间不存在");
        }
        var KvEntitys = await GetPublicNameSpaceKvEntitys(nsId, cancellationToken);
        var kvs = ToPublicNameSpaceAppKvs(nsEntity, KvEntitys);
        return RrExtensions.Success(kvs);
    }

    public async Task<Rr<IList<AppKv>>> GetAppKvs(int appId, int? nsId = null, CancellationToken cancellationToken = default)
    {
        if(nsId == null)
        {
            return await GetAllAppKvs(appId, cancellationToken);
        }
        return await GetAppNamespaceKvs(appId, nsId.Value, cancellationToken);
    }
    private async Task<Rr<IList<AppKv>>> GetAllAppKvs(int appId, CancellationToken cancellationToken = default)
    {
        var appEntity = await GetAppEntity(appId, true, cancellationToken);
        if (appEntity == null)
        {
            return RrExtensions.Fail<IList<AppKv>>("应用不存在");
        }
        var appNameSpaceEntitys = await GetAppNameSpaceEntitys(appId, cancellationToken);
        var appKvEntitys = await GetAppKvEntitys(appId, cancellationToken);
        var appKvs = ToAppKvs(appNameSpaceEntitys, appKvEntitys.appKvEntitys, appKvEntitys.inheritKvEntitys);
        return RrExtensions.Success(appKvs);
    }
    private async Task<Rr<IList<AppKv>>> GetAppNamespaceKvs(int appId, int nsId, CancellationToken cancellationToken = default)
    {
        var appEntity = await GetAppEntity(appId, true, cancellationToken);
        if (appEntity == null)
        {
            return RrExtensions.Fail<IList<AppKv>>("应用不存在");
        }
        var nsEntity = await GetAppNameSpaceEntity(appId, nsId, true, cancellationToken);
        if(nsEntity == null)
        {
            return RrExtensions.Fail<IList<AppKv>>("应用命名空间不存在");
        }
        var kvEntitys = await GetAppKvEntitys(appId, nsId, cancellationToken);
        var appKvs = ToAppKvs(nsEntity, kvEntitys.appKvEntitys, kvEntitys.inheritKvEntitys); 
        return RrExtensions.Success(appKvs);
    }

    public async Task<Rr<AppKv>> NewKv(int nsId, string key, string value, string? remarks, CancellationToken cancellationToken = default)
    {
        var nsEntity = await GetNameSpaceEntity(nsId, true, cancellationToken);
        if(nsEntity == null)
        {
            return RrExtensions.Fail<AppKv>("命名空间不存在");
        }
        if (await IsKvEntityExist(nsId, key, null, cancellationToken))
        {
            return RrExtensions.Fail<AppKv>($"配置{key} 已存在");
        }

        var kvEntity_new = new TKvEntity(key, value, nsId, nsEntity.AppId, remarks);
        await EntityAdd(kvEntity_new, cancellationToken);

        return RrExtensions.Success(ToAppKv(kvEntity_new, nsEntity));
    }

    public async Task<Rr<AppKv>> AlterKv(int nsId, int kvId, string key, string value, string? remarks, CancellationToken cancellationToken = default)
    {
        var nsEntity = await GetNameSpaceEntity(nsId, true, cancellationToken);
        if(nsEntity == null)
        {
            return RrExtensions.Fail<AppKv>("所属命名空间不存在");
        }
        var kvEntity = await GetKvEntity(kvId, false, cancellationToken);
        if (kvEntity == null)
        {
            return RrExtensions.Fail<AppKv>("配置不存在");
        }

        //公共命名空间key
        if (nsEntity.IsPublicNameSpace())
        {
            if (kvEntity.NsId != nsEntity.NsId)
            {
                return RrExtensions.Fail<AppKv>("key不属于该命名空间");
            }
            if (await IsKvEntityExist(nsEntity.NsId, key, kvId, cancellationToken))
            {
                return RrExtensions.Fail<AppKv>($"配置{key} 已存在");
            }

            kvEntity.Alter(key, value, remarks);
            await EntityEdit(kvEntity, cancellationToken);
            return RrExtensions.Success(ToAppKv(kvEntity, nsEntity));
        }

        //app 命名空间
        //继承于公共命名空间
        if (nsEntity.IsInheritPublicNameSpace())
        {
            if(kvEntity.NsId != nsEntity.NsId)//key继承于公共命名空间 未新建key
            {
                if (kvEntity.NsId != nsEntity.InheritNsId)
                {
                    return RrExtensions.Fail<AppKv>("key不属于该命名空间");
                }

                var newKv = await GetKvEntity(nsEntity.NsId, key, false, cancellationToken);
                if (newKv == null)
                {
                    newKv = new TKvEntity(key, value, nsEntity.NsId, nsEntity.AppId, remarks);
                    await EntityAdd(newKv, cancellationToken);
                    return RrExtensions.Success(ToAppKv(newKv, nsEntity));
                }
                newKv.Alter(key, value, remarks);
                await EntityEdit(kvEntity, cancellationToken);
                return RrExtensions.Success(ToAppKv(newKv, nsEntity));
            }

            //key继承于公共命名空间 已新建key
            kvEntity.Alter(key, value, remarks);
            await EntityEdit(kvEntity, cancellationToken);
            return RrExtensions.Success(ToAppKv(kvEntity, nsEntity));
        }

        //未继承公共命名空间
        if (kvEntity.NsId != nsEntity.NsId)
        {
            return RrExtensions.Fail<AppKv>("key不属于该命名空间");
        }
        if (await IsKvEntityExist(kvEntity.NsId, key, kvId, cancellationToken))
        {
            return RrExtensions.Fail<AppKv>($"配置{key} 已存在");
        }
        kvEntity.Alter(key, value, remarks);
        await EntityEdit(kvEntity, cancellationToken);
        return RrExtensions.Success(ToAppKv(kvEntity, nsEntity));
    }

    public async Task<Rr<int>> DeleteKv(int nsId, int kvId, CancellationToken cancellationToken = default)
    {
        var nsEntity = await GetNameSpaceEntity(nsId, true, cancellationToken);
        if (nsEntity == null)
        {
            return RrExtensions.Fail("命名空间不存在");
        }
        var kvEntity = await GetKvEntity(kvId, false, cancellationToken);
        if (kvEntity == null)
        {
            return RrExtensions.Fail("配置不存在");
        }

        //公共命名空间
        if (nsEntity.IsPublicNameSpace())
        {
            if(kvEntity.NsId != nsEntity.NsId)
            {
                return RrExtensions.Fail("配置不属于该命名空间");
            }
            await EntityDelete(kvEntity, cancellationToken);
            return RrExtensions.Success();
        }

        //app命名空间
        // 继承了公共命名空间 未新建key
        if (kvEntity.NsId != nsEntity.NsId)
        {
            return RrExtensions.Fail("继承于公共命名空间 不能删除");
        }
        await EntityDelete(kvEntity, cancellationToken);
        return RrExtensions.Success();
    }
}
