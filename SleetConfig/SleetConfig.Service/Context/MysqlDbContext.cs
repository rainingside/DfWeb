using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;
using SleetConfig.Service.Entitys;
using SleetHelper.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SleetConfig.Service.Context;

public partial class MysqlDbContext : DbContextBase
{
    public MysqlDbContext(DbContextOptions<MysqlDbContext> options)
     : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TAppEntity>(entity => {
            entity.ToTable("tapp");
            entity.HasKey(p => p.AppId);
        });
        modelBuilder.Entity<TNameSpaceEntity>(entity => {
            entity.ToTable("tnamespace");
            entity.HasKey(p => p.NsId);
        });
        modelBuilder.Entity<TKvEntity>(entity => {
            entity.ToTable("tkv");
            entity.HasKey(p => p.KvId);
        });
        modelBuilder.Entity<TUserEntity>(entity => {
            entity.ToTable("tuser");
            entity.HasKey(p => p.UserId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
