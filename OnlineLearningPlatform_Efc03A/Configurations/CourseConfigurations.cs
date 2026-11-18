using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform_Efc03A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.Configurations
{
    public class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(C => C.Id);
            builder.Property(C => C.Titel)
                   .IsRequired(true)
                   .HasMaxLength(100);
            builder.Property(C => C.Description)
                   .HasMaxLength(500)
                   .IsRequired(false);
            builder.Property(C => C.Price).HasColumnType("decimal(10,2)");
           
        }
    }
}
