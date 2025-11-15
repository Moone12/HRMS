using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity
{
    public class RoleInfoConfig : IEntityTypeConfiguration<RoleInfo>
    {
        public void Configure(EntityTypeBuilder<RoleInfo> builder)
        {
            builder.ToTable("T_RoleInfos");
            builder.Property(x => x.RoleName).HasMaxLength(20).IsRequired();
            builder.Property(x => x.Remark).HasMaxLength(200).IsRequired();
            // 配置了多对多的关系 
            //中间表是T_UserInfos_RoleInfos
            builder.HasMany<UserInfo>(s => s.UserInfos).WithMany(s => s.RoleInfos).UsingEntity(a => a.ToTable("T_UserInfos_RoleInfos"));
        }
    }
}
