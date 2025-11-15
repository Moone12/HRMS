using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity
{
    public class PermissionInfoConfig : IEntityTypeConfiguration<PermissionInfo>
    {
        public void Configure(EntityTypeBuilder<PermissionInfo> builder)
        {
            builder.ToTable("T_PermissionInfos");
            builder.Property(x => x.PermissionName).HasMaxLength(20).IsRequired();
            builder.Property(x => x.PermissionCode).HasMaxLength(20).IsRequired();
            builder.Property(x => x.PermissionDescription).HasMaxLength(500).IsRequired();
            // 中间表是T_RoleInfos_Permissions
            builder.HasMany<RoleInfo>(s => s.RoleInfos).WithMany(s => s.PermissionInfos).UsingEntity(a => a.ToTable("T_RoleInfos_Permissions"));


            // 配置一对一的关系
            builder.HasOne<PermissionApi>(p => p.PermissionApi).WithOne(p => p.PermissionInfo).HasForeignKey<PermissionApi>(d => d.PermissionId);

            builder.HasOne<PermissionMenu>(p => p.PermissionMenu).WithOne(p => p.PermissionInfo).HasForeignKey<PermissionMenu>(d => d.PermissionId);

            builder.HasOne<PermissionPoint>(p => p.PermissionPoint).WithOne(p => p.PermissionInfo).HasForeignKey<PermissionPoint>(d => d.PermissionId);
        }
    }
}
