using SleetConfig.Models;
using SleetGeneral.RequestResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.IService;

/// <summary>
/// IAdminService.App
/// </summary>
public partial interface IAdminService
{
    Task<Rr<IList<App>>> GetApps(CancellationToken cancellationToken = default);

    Task<Rr<App>> NewApp(string appName, CancellationToken cancellationToken = default);

    Task<Rr<App>> AlterApp(int appId, string appName, CancellationToken cancellationToken = default);

    Task<Rr<int>> DeleteApp(int appId, CancellationToken cancellationToken = default);
}
