using Google.Protobuf.Compiler;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.EntityFrameworkCore;

namespace SleetConfig.Service.Context;

public class DbContextBase : DbContext
{
    public DbContextBase(DbContextOptions<DbContextBase> options) : base(options)
    {

    }
    public DbContextBase(DbContextOptions<MysqlDbContext> options) : base(options)
    {

    }
}

