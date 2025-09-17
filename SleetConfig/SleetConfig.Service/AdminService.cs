using Google.Protobuf.WellKnownTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SleetConfig.IService;
using SleetConfig.Models;
using SleetConfig.Service.Context;
using SleetConfig.Service.Entitys;
using SleetHelper.EF;
using SleetHelper.EF.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service;

/// <summary>
/// AdminService
/// </summary>
public partial class AdminService : BaseService<DbContextBase>, IAdminService
{
    public AdminService(DbContextBase dbContext) : base(dbContext)
    {
    }

    #region ef实体查询


    #endregion

    #region TEntity to model
    
    #endregion
}
