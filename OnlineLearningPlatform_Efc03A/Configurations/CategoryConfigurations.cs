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

        }


    }
}

