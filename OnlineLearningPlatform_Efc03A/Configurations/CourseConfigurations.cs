using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineLearningPlatform_Efc03A.Enums;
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
            // (1 - M) : Instractor -- courses
            builder.HasOne(C => C.Publisher)
                   .WithMany(I => I.Publish)
                   .HasForeignKey(C => C.PublisherId);
            //(1 - M) : Category -- courses
            builder.HasOne(C=> C.Category)
                   .WithMany(C=>C.Courses)
                   .HasForeignKey(C=>C.CategoryId);
            // Data Seeding 
            builder.HasData(new Course[]
            {
                new Course {Id = 1, Titel = "Front End Development", Price = 5000, CategoryId =  2, IsPublished = false, PublisherId = 1, CourseLevel = Level.Beginner },
                new Course {Id = 2, Titel = "Front End Angular", Price = 7000, CategoryId =  5, IsPublished = true, PublishedDate = new DateTime(20/10/2011), PublisherId = 1, CourseLevel = Level.Intermediate },
                new Course {Id = 3, Titel = "Front End Development", Price = 9000, CategoryId =  2, IsPublished = false, PublishedDate = new DateTime(20/10/2012), PublisherId = 1, CourseLevel = Level.Advanced  },
                new Course {Id = 4, Titel = "Front End React", Price = 10000, CategoryId =  4, IsPublished = true, PublishedDate = new DateTime(20/10/2013), PublisherId = 1 ,CourseLevel = Level.Beginner},
                new Course {Id = 5, Titel = "Front End Development", Price = 11000, CategoryId =  2, IsPublished = true, PublishedDate = new DateTime(20/10/2014), PublisherId = 1, CourseLevel = Level.Advanced },
                new Course {Id = 6, Titel = "Asp.net Development", Price = 12000, CategoryId =  7, IsPublished = true, PublishedDate = new DateTime(20/10/2013), PublisherId = 3, CourseLevel = Level.Intermediate },

            });
        }
    }
}
