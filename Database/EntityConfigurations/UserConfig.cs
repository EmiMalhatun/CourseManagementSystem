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
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable(nameof(User), "dbo");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasDefaultValue(DataStatus.Active);
            builder.Property(x => x.FullName).HasMaxLength(256).IsRequired();

            builder.HasOne(s => s.Role).WithMany(s => s.Users).HasForeignKey(s => s.RoleId).OnDelete(deleteBehavior : DeleteBehavior.Cascade);
        }
    }
}
