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
/// AdminService.App
/// </summary>
public partial class AdminService
{
    public async Task<Rr<IList<App>>> GetApps(CancellationToken cancellationToken = default)
    {
        var tappEntitys = await GetAppEntitys(true, cancellationToken);
        var apps = ToApps(tappEntitys);
        return RrExtensions.Success(apps);
    }

    public async Task<Rr<App>> NewApp(string appName, CancellationToken  cancellationToken = default)
    {
        if(await IsAppEntityExist(appName, null, cancellationToken))
        {
            return RrExtensions.Fail<App>($"应用名称: {appName} 重复");
        }

        var newAppEntity = new TAppEntity(appName);
        await EntityAdd(newAppEntity, cancellationToken);
        return RrExtensions.Success(ToApp(newAppEntity));
    }

    public async Task<Rr<App>> AlterApp(int appId, string appName, CancellationToken cancellationToken = default)
    {
        var appEntity = await GetAppEntity(appId, false, cancellationToken);
        if (appEntity == null)
        {
            return RrExtensions.Fail<App>("应用不存在");
        }
        if (await IsAppEntityExist(appName, appId, cancellationToken))
        {
            return RrExtensions.Fail<App>($"应用名称: {appName} 重复");
        }

        appEntity.Alter(appName);
        await EntityEdit(appEntity, cancellationToken);
        return RrExtensions.Success(ToApp(appEntity));
    }

    public async Task<Rr<int>> DeleteApp(int appId, CancellationToken cancellationToken = default)
    {
        var appEntity = await GetAppEntity(appId, false, cancellationToken);
        if (appEntity == null)
        {
            return RrExtensions.Fail("应用不存在");
        }

        var nsEntitys = await GetAppNameSpaceEntitys(appId, false, cancellationToken);
        var kvEntitys = await GetAppKvEntitys(appId, false, cancellationToken);

        await ExecuteTransaction(async () => {

            await EntityDelete(kvEntitys, cancellationToken);
            await EntityDelete(nsEntitys, cancellationToken);
            await EntityDelete(appEntity, cancellationToken);
        }, cancellationToken);
        return RrExtensions.Success();
    }
}
