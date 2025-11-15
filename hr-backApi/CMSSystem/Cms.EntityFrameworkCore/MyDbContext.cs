using Cms.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Cms.EntityFrameworkCore
{
    public class MyDbContext:DbContext
    {
        public DbSet<UserInfo> Users { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<RoleInfo> RoleInfos { get; set; }

        public DbSet<PermissionInfo> PermissionInfos { get; set; }

        // 添加如下三个对应的Dbset
        public DbSet<PermissionApi> PermissionApiInfos { get; set; }

        public DbSet<PermissionMenu> PermissionMenuInfos { get; set; }

        public DbSet<PermissionPoint> PermissionPointInfos { get; set; }

        public MyDbContext(DbContextOptions options):base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // modelBuilder.ApplyConfigurationsFromAssembly(this.GetType().Assembly);
           var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cms.Entity.dll");
           Assembly assembly = Assembly.LoadFrom(path);
           var types = assembly.GetTypes();
            foreach (var type in types)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(type.Assembly);
            }
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
