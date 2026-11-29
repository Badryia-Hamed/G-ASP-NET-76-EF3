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
    internal class EnrollmentConfigurations : IEntityTypeConfiguration<Enrollment>
    {
        public void Configure(EntityTypeBuilder<Enrollment> builder)
        {
            builder.HasKey(E => new { E.CourseId, E.StudentId });
            builder.Property(E => E.ProgressPercentage).HasPrecision(5, 2);
            builder.Property(E => E.FinalGrade).HasPrecision(5, 2);
            builder.ToTable(E =>
            {
                E.HasCheckConstraint("ck_Enrollment_FinalGrade_Constraint", "EnrollmentStatus = 1 OR FinalGrade IS NULL ");
                E.HasCheckConstraint("ck_Enrollment_ProgressPercentage_Constraint", "ProgressPercentage >= 0 AND ProgressPercentage <= 100");
            });
        }
    }
}
