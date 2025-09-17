using Google.Protobuf.WellKnownTypes;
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
/// AdminService.NameSpace
/// </summary>
public partial class AdminService
{
    public async Task<Rr<IList<AppNameSpace>>> GetPublicNameSpaces(CancellationToken cancellationToken = default)
    {
        var nsEntitys = await GetPublicNameSpaceEntitys(true, cancellationToken);
        var publicNameSpaces = ToPublicNameSpaces(nsEntitys);
        return RrExtensions.Success(publicNameSpaces);
    }

    public async Task<Rr<IList<AppNameSpace>>> GetAppNameSpaces(int appId, CancellationToken cancellationToken = default)
    {
        var nsEntitys = await GetAppNameSpaceEntitys(appId, cancellationToken);
        var appNameSpaces = ToAppNameSpaces(nsEntitys);
        return RrExtensions.Success(appNameSpaces);
    }

    public async Task<Rr<AppNameSpace>> NewPublicNameSpace(string nsName, CancellationToken cancellationToken = default)
    {
        if(await IsPublicNameSpaceEntityExist(nsName, null, cancellationToken))
        {
            return RrExtensions.Fail<AppNameSpace>("命名空间名称重复");
        }

        var nsEntity_new = new TNameSpaceEntity(nsName);
        await EntityAdd(nsEntity_new, cancellationToken);
        return RrExtensions.Success(ToAppNameSpace(nsEntity_new));
    }

    public async Task<Rr<AppNameSpace>> NewAppNameSpace(int appId, string nsName, int? inheritNsId, CancellationToken cancellationToken = default)
    {
        if ( ! await IsAppEntityExist(appId, cancellationToken))
        {
            return RrExtensions.Fail<AppNameSpace>("应用不存在");
        }
        var existNsEntity = await GetAppNameSpaceEntity(appId, nsName, true, cancellationToken);
        if(await IsAppNameSpaceEntityExist(appId, nsName, null, cancellationToken))
        {
            return RrExtensions.Fail<AppNameSpace>($"命名空间名称：{nsName} 已存在");
        }

        TNameSpaceEntity? inheritNsEntity = null;
        if(inheritNsId != null)
        {
            inheritNsEntity = await GetNameSpaceEntity(inheritNsId.Value, true, cancellationToken);
            if(inheritNsEntity == null || !inheritNsEntity.IsPublicNameSpace())
            {
                return RrExtensions.Fail<AppNameSpace>($"要关联的公共命名空间不存在");
            }
        }

        var nsEntity_new = new TNameSpaceEntity(appId, nsName, inheritNsId);
        await EntityAdd(nsEntity_new, cancellationToken);
        return RrExtensions.Success(ToAppNameSpace(nsEntity_new, inheritNsEntity));
    }

    public async Task<Rr<AppNameSpace>> AlterNameSpace(int nsId, string nsName, int? inheritNsId, CancellationToken cancellationToken = default)
    {
        var nsEntity = await GetNameSpaceEntity(nsId, false, cancellationToken);
        if (nsEntity == null)
        {
            return RrExtensions.Fail<AppNameSpace>($"命名空间不存在");
        }
        if(nsEntity.IsPublicNameSpace())
        {
            if(await IsPublicNameSpaceEntityExist(nsName, nsId, cancellationToken))
            {
                return RrExtensions.Fail<AppNameSpace>($"命名空间: {nsName} 重复");
            }
        }
        else
        {
            if (await IsAppNameSpaceEntityExist(nsEntity.AppId!.Value, nsName, nsId, cancellationToken))
            {
                return RrExtensions.Fail<AppNameSpace>($"命名空间: {nsName} 重复");
            }
        }
        TNameSpaceEntity? inheritNsEntity = null;
        if (inheritNsId != null)
        {
            inheritNsEntity = await GetNameSpaceEntity(inheritNsId.Value, true, cancellationToken);
            if (inheritNsEntity == null || !inheritNsEntity.IsPublicNameSpace())
            {
                return RrExtensions.Fail<AppNameSpace>($"要关联的公共命名空间不存在");
            }
        }

        nsEntity.Alter(nsName, inheritNsId);
        await EntityEdit(nsEntity, cancellationToken);
        return RrExtensions.Success(ToAppNameSpace(nsEntity, inheritNsEntity));
    }

    public async Task<Rr<int>> DeleteNameSpace(int nsId, CancellationToken cancellationToken = default)
    {
        var nsEntity = await GetNameSpaceEntity(nsId, false, cancellationToken);
        if(nsEntity == null)
        {
            return RrExtensions.Fail("命名空间不存在");
        }
        IList<TNameSpaceEntity> appNsEntitys = new List<TNameSpaceEntity>();
        if(nsEntity.IsPublicNameSpace())
        {
            appNsEntitys = await GetAppNameSpaceEntitysInheritPublicNameSpace(nsId, false, cancellationToken);
            foreach(var item in appNsEntitys)
            {
                item.ClearInheritPublicNameSpace();
            }
        }
        var kvEntitys = await GetNameSpaceKvEntitys(nsId, false, cancellationToken);

        await ExecuteTransaction(async () => {
            await EntityDelete(nsEntity, cancellationToken);
            if(appNsEntitys.Any())
            {
                await EntityEdit(appNsEntitys, cancellationToken);
            }
            if(kvEntitys.Any())
            {
                await EntityDelete(kvEntitys, cancellationToken);
            }
        }, cancellationToken);
        return RrExtensions.Success();
    }
}
