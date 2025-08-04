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
    public class InstructorConfig : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.ToTable(nameof(Instructor), "dbo");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasDefaultValue(DataStatus.Active);
            builder.Property(x => x.Bio).HasMaxLength(256).IsRequired();
        }
    }
}
