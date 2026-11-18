using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string EmailAddress { get; set; }
        public DateOnly DateOfBirth { get; set; }

        // (Many-To-Many) : Many Student can Enroll Many Courses
        public List<Enrollment> Courses { get; set; }

       
       

    }
}
