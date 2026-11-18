using OnlineLearningPlatform_Efc03A.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Titel { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public Level StudentLevel { get; set; } // Enum
        public bool IsPublished { get; set; } // Only published courses accept enrollments.
        public DateTime? PublishedDate { get; set; }

        // (One-To-Many) : Instractor Publishes Many Courses
        public int PublisherId { get; set; }
        public Instructor Publisher { get; set; }

        // (One-To-Many) : Category has Many Courses
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        // (Many-To-Many) : Many Student can Enroll Many Courses
        public List<Enrollment> Students { get; set; }
    }
}
