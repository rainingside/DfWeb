using Microsoft.EntityFrameworkCore.ChangeTracking;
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
/// UserService.Login
/// </summary>
public partial class UserService
{
    public async Task<Rr<bool>> CheckSystemFirstUse(CancellationToken cancellationToken = default)
    {
        var isFirstUse = await IsSystemFirstUse(cancellationToken);
        return RrExtensions.Success(isFirstUse);
    }

    public async Task<Rr<int>> CreateAdminUser(string userCode, string encryptPassword, CancellationToken cancellationToken = default)
    {
        var isFirstUse = await IsSystemFirstUse(cancellationToken);
        if( ! isFirstUse)
        {
            return RrExtensions.Fail("已建立管理员账户，请登录");
        }

        var adminUser = new TUserEntity(userCode, encryptPassword, true);
        await EntityAdd(adminUser, cancellationToken);
        return RrExtensions.Success();
    }

    public async Task<Rr<LoginUser>> VerifyLoginUser(string userCode, string encryptPassword, CancellationToken cancellationToken = default)
    {
        var userEntity = await GetUserEntity(userCode, true, cancellationToken);
        if (userEntity == null)
        {
            return RrExtensions.Fail<LoginUser>("用户名 或 密码 输入错误");
        }
        if(userEntity.Password != encryptPassword)
        {
            return RrExtensions.Fail<LoginUser>("用户名 或 密码 输入错误");
        }
        return RrExtensions.Success(ToLoginUser(userEntity));
    }


    public async Task<Rr<int>> AlterUserCode(int userId, string newUserCode, CancellationToken cancellationToken = default)
    {
        var userEntity = await GetUserEntity(userId, false, cancellationToken);
        if(userEntity == null)
        {
            return RrExtensions.Fail("用户不存在");
        }

        userEntity.UpdateUserCode(newUserCode);
        await EntityEdit(userEntity, cancellationToken);
        return RrExtensions.Success();
    }

    public async Task<Rr<int>> ResetPassword(int userId, string oldPassword, string newPassword, CancellationToken cancellationToken = default)
    {
        var userEntity = await GetUserEntity(userId, false, cancellationToken);
        if (userEntity == null)
        {
            return RrExtensions.Fail("用户不存在");
        }

        if(userEntity.Password != oldPassword)
        {
            return RrExtensions.Fail("输入旧密码错误");
        }

        userEntity.UpdatePassword(newPassword);
        await EntityEdit(userEntity, cancellationToken);
        return RrExtensions.Success();
    }
}
