using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string  FullName { get; set; }
        public string EmailAddress { get; set; }
        public string Biography { get; set; }
        public DateTime JoinningDate { get; set; }
        
        // (One-To-Many) : Instractor Publishes Many Courses
        public Course CoursePublication { get; set; }

    }
}
