using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cms.Entity
{
    public class DepartmentConfig : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("T_Departments");
            builder.Property(x => x.DepartmentName).HasMaxLength(20).IsRequired();
            builder.Property(x => x.DepartmentCode).HasMaxLength(20).IsRequired();
            builder.Property(x => x.DepartmentDescription).IsRequired();
            builder.Property(x => x.City).HasMaxLength(16).IsRequired();
            builder.Property(x => x.Manager).HasMaxLength(16).IsRequired();

        }
    }
}
