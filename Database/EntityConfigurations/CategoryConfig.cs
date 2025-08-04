using CourseManagementSystem.DomainLayer;
using DomainLayer.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Database.EntityConfigurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable(nameof(Category), "dbo");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasDefaultValue(DataStatus.Active);
            builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
        }
    }
}
