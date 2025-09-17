using SleetHelper.EF.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SleetConfig.IService;

/// <summary>
/// IAdminService
/// </summary>
public partial interface IAdminService : IBaseService<DbContext>
{
}
