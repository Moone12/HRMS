using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity
{
    public class PermissionMenuConfig : IEntityTypeConfiguration<PermissionMenu>
    {
        public void Configure(EntityTypeBuilder<PermissionMenu> builder)
        {
            builder.ToTable("T_PermissionMenus");
            builder.Property(x => x.MenuIcon).HasMaxLength(200);
            builder.Property(x => x.MenunOrder).HasMaxLength(20);
        }
    }
}
