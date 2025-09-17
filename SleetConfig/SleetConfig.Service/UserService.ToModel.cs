using SleetConfig.Models;
using SleetConfig.Service.Entitys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service;

/// <summary>
/// UserService.ToModel
/// </summary>
public partial class UserService
{
    private LoginUser ToLoginUser(TUserEntity userEntity)
    {
        return new LoginUser { 
            UserId = userEntity.UserId,
            UserCode = userEntity.UserCode
        };
    }
}
