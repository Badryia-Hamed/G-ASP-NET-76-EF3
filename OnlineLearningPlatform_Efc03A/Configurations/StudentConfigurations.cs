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
    public class StudentConfigurations : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasKey(S => S.Id);
            builder.Property(S => S.FullName)
                   .IsRequired(true)
                   .HasMaxLength(100);
            builder.Property(S => S.EmailAddress)
                   .HasMaxLength(50)
                   .IsRequired(true);
            
        }
    }
}
