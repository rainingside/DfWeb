using SleetConfig.Models;
using SleetGeneral.RequestResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.IService;

/// <summary>
/// IAdminService.NameSpace
/// </summary>
public partial interface IAdminService
{
    Task<Rr<IList<AppNameSpace>>> GetPublicNameSpaces(CancellationToken cancellationToken = default);

    Task<Rr<IList<AppNameSpace>>> GetAppNameSpaces(int appId, CancellationToken cancellationToken = default);

    Task<Rr<AppNameSpace>> NewPublicNameSpace(string nsName, CancellationToken cancellationToken = default);

    Task<Rr<AppNameSpace>> NewAppNameSpace(int appId, string nsName, int? inheritNsId, CancellationToken cancellationToken= default);

    Task<Rr<AppNameSpace>> AlterNameSpace(int nsId, string nsName, int? inheritNsId, CancellationToken cancellationToken = default);

    Task<Rr<int>> DeleteNameSpace(int nsId, CancellationToken cancellationToken = default);
}
