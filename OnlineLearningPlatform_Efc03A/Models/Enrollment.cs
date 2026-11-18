using OnlineLearningPlatform_Efc03A.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.Models
{
    public class Enrollment
    {
        public int CourseId { get; set; } // PK Fluent
        public Course Course { get; set; }

        public int StudentId { get; set; } // PK Fluent
        public Student Student { get; set; }

        public DateTime EnrollmentDate { get; set; }
        public decimal ProgressPercentage { get; set; } 
        public Status EnrollmentStatus { get; set; } // Enum 
        public decimal? FinalGrade { get; set; }

        public void PrograssIncreese(decimal Progress)
        {
            if(ProgressPercentage < 0 || ProgressPercentage > 100)
            {
                throw new ArgumentOutOfRangeException();
            }
            if(ProgressPercentage == 100)
            {
                EnrollmentStatus = Status.Completed;
            }
        }
        

        
    }
}
