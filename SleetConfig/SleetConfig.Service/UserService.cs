using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SleetHelper.EF.Base;
using SleetConfig.IService;
using SleetConfig.Service.Context;

namespace SleetConfig.Service;

/// <summary>
/// UserService
/// </summary>
public partial class UserService : BaseService<DbContextBase>, IUserService
{
    public UserService(DbContextBase dbContext) : base(dbContext)
    {
    }
}
