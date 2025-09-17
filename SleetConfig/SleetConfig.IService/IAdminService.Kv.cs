using SleetConfig.Models;
using SleetGeneral.RequestResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.IService;

/// <summary>
/// IAdminService.Kv
/// </summary>
public partial interface IAdminService
{
    Task<Rr<IList<AppKv>>> GetPublicNameSpaceKvs(int? nsId, CancellationToken cancellationToken = default);

    Task<Rr<IList<AppKv>>> GetAppKvs(int appId, int? nsId = null, CancellationToken cancellationToken = default);

    Task<Rr<AppKv>> NewKv(int nsId, string key, string value, string? remarks, CancellationToken cancellationToken = default);

    Task<Rr<AppKv>> AlterKv(int nsId, int kvId, string key, string value, string? remarks, CancellationToken cancellationToken = default);

    Task<Rr<int>> DeleteKv(int nsId, int kvId, CancellationToken cancellationToken = default);
}
