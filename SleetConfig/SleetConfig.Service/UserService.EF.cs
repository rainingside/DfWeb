using SleetConfig.Service.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service;

/// <summary>
/// UserService.EF
/// </summary>
public partial class UserService
{
    #region TUserEntity
    private async Task<bool> IsSystemFirstUse(CancellationToken cancellationToken = default)
    {
        return ! (await AnyAsync<TUserEntity>(p => true, cancellationToken));
    }

    private async Task<TUserEntity?> GetUserEntity(int userId, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TUserEntity>(p => p.UserId == userId, isNonCache, cancellationToken);
    }

    private async Task<TUserEntity?> GetUserEntity(string userCode, bool isNonCache = true, CancellationToken cancellationToken = default)
    {
        return await FirstOrDefault<TUserEntity>(p => p.UserCode == userCode, isNonCache, cancellationToken);
    }
    #endregion
}
