using Microsoft.EntityFrameworkCore;
using SleetGeneral.RequestResponse;
using SleetHelper.EF.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.IService;

/// <summary>
/// IUserService
/// </summary>
public partial interface IUserService : IBaseService<DbContext>
{
    
}
