using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        // (Self-Relationship) : Category/ SubCategories 
        public int? ParentCategoryId { get; set; }
        public Category? ParentCategory { get; set; }      

        public List<Category> SubCategories { get; set; }

        // (One-To-Many) : Category has Many Courses
        public List<Course> Courses { get; set; }    







    }
}
