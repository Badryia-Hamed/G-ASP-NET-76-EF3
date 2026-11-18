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
    internal class InstractorConfigurations : IEntityTypeConfiguration<Instructor>
    {
        public void Configure(EntityTypeBuilder<Instructor> builder)
        {
            builder.HasKey(I => I.Id);
            builder.Property(I => I.FullName)
                   .IsRequired(true)
                   .HasMaxLength(100);
            builder.Property(I => I.EmailAddress)
                   .HasMaxLength(50)
                   .IsRequired(true);
            builder.Property(I => I.Biography)
                   .IsRequired(false)
                   .HasMaxLength(500);
            // Data Seeding 
            builder.HasData(new Instructor[]
            {
                new Instructor{Id = 1 , FullName = "Omer Said", Biography = "Front-end Developer",EmailAddress = "Omer@gmail.com", JoinningDate = new DateTime(10/10/2010)},
                new Instructor{Id = 2 , FullName = "Ahmed Amr", Biography = "Mobile Developer",EmailAddress = "Ahmed@gmail.com", JoinningDate = new DateTime(10/10/2010)},
                new Instructor{Id = 3 , FullName = "Mostafa Ahmed", Biography = "Backend Developer",EmailAddress = "Mostafa@gmail.com", JoinningDate = new DateTime(10/10/2010)},
            });
                   
        }
    }
}
