using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service.Entitys;

public class TUserEntity
{
    protected TUserEntity() { }

    /// <summary>
    /// 用户Id
    /// </summary>
    public int UserId { get; set; }
    /// <summary>
    /// 账号
    /// </summary>
    public string UserCode { get; set; }
    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; }
    /// <summary>
    /// 是否管理员
    /// </summary>
    public bool IsAdmin { get; set; }

    public TUserEntity(string userCode, string encryptPassword, bool isAdmin)
    {
        UserCode = userCode;
        Password = encryptPassword;
        IsAdmin = isAdmin;
    }

    public void UpdateUserCode(string newUserCode)
    {
        UserCode = newUserCode;
    }

    public void UpdatePassword(string newPassword)
    {
        Password = newPassword;
    }
}
