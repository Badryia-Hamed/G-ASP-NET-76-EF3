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
    public class CategoryConfigurations : IEntityTypeConfiguration<Category>
    {
       public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasOne(C => C.ParentCategory)
                   .WithMany(C => C.SubCategories)
                   .HasForeignKey(C => C.ParentCategoryId)
                   .OnDelete(DeleteBehavior.NoAction);
            //Date Seeding
            builder.HasData(new Category[]
            {
                new Category{ Id = 1,Name = "Programming/Development", Description = " Masters Of Clarifies Propgramming Concepts and Improving Your Abelity To Reach out your First Jop "},
                new Category{ Id = 2, Name = "WebDevelopment", Description = "Every Wep Tecnology", ParentCategoryId = 1},
                new Category{ Id = 3, Name = "Front-End", Description = "Designes & More",ParentCategoryId=2 },
                new Category{ Id = 4, Name = "React", Description = "Front-end Development Using ReactFramework",ParentCategoryId=3 },
                new Category{ Id = 5, Name = "Angular", Description ="Front-end Development Using AngularFramework", ParentCategoryId=3},
                new Category{ Id = 6, Name = "Back-End", Description = "ProgramInfrastructure & More",ParentCategoryId=2 },
                new Category{ Id = 7, Name = "Asp.Net", Description ="Backend Development Using Asp.Net", ParentCategoryId=6},
                new Category{ Id = 8, Name = "Node.Js", Description ="Backend Development Using Node.Js", ParentCategoryId=6},
            });


        }


    }
}

