using SleetConfig.Models;
using SleetGeneral.RequestResponse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.IService;

/// <summary>
/// IUserService.Login
/// </summary>
public partial interface IUserService
{
    Task<Rr<bool>> CheckSystemFirstUse(CancellationToken cancellationToken = default);

    Task<Rr<int>> CreateAdminUser(string userCode, string encryptPassword, CancellationToken cancellationToken = default);

    Task<Rr<LoginUser>> VerifyLoginUser(string userCode, string encryptPassword, CancellationToken cancellationToken = default);

    Task<Rr<int>> AlterUserCode(int userId, string newUserCode, CancellationToken cancellationToken = default);

    Task<Rr<int>> ResetPassword(int userId, string oldPassword, string newPassword, CancellationToken cancellationToken = default);
}
