using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform_Efc03A.Contexts;
using OnlineLearningPlatform_Efc03A.Enums;
using OnlineLearningPlatform_Efc03A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A
{
    public class DbInitializer 
    {
        public static void SeedStudentData(OnlineLearningDbContext context)
        {
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
            if(!context.Students.Any())
            {
                context.Students.AddRange(new Student[]
                {
                    new Student{ FullName = "Ahmed Adel",EmailAddress = "Ahmed123@gmail.come",DateOfBirth = new DateOnly (2001, 1,1) } ,
                    new Student{ FullName = "Sara Ahmed",EmailAddress = "Sara123@gmail.come",DateOfBirth = new DateOnly (2000, 1,1) },
                    new Student{ FullName = "Nada Khalid",EmailAddress = "Nada123@gmail.come",DateOfBirth = new DateOnly (1997, 1,1) },
                    new Student{ FullName = "Asmaa Mohammed",EmailAddress = "Asmaa123@gmail.come",DateOfBirth = new DateOnly (1998, 1,1) } ,
                    new Student{ FullName = "Mohamed Ahmed",EmailAddress = "Mohamed23@gmail.come",DateOfBirth = new DateOnly (1999, 1,1) } 

                });
                context.SaveChanges();
            }
        }

        public static void SeedEnrollmentData(OnlineLearningDbContext context)
        {
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
            if (!context.Enrollments.Any())
            {
                context.Enrollments.AddRange(new Enrollment[]
                {
                    new Enrollment { CourseId = 2, StudentId = 1, EnrollmentDate = new DateTime(2010, 12, 12) , EnrollmentStatus = Status.Completed, FinalGrade = 100 },
                    new Enrollment { CourseId = 6, StudentId = 1, EnrollmentDate = new DateTime(2013, 9, 10)  , EnrollmentStatus = Status.Completed, FinalGrade = 100 },
                    new Enrollment { CourseId = 6, StudentId = 2, EnrollmentDate = new DateTime(2013, 9, 11)  , EnrollmentStatus = Status.Completed, FinalGrade = 100 },
                    new Enrollment { CourseId = 2, StudentId = 4, EnrollmentDate = new DateTime(2011, 2, 10)  , EnrollmentStatus = Status.Completed, FinalGrade = 100 },
                    new Enrollment { CourseId = 1, StudentId = 3, EnrollmentDate = new DateTime(2010, 12, 12) , EnrollmentStatus = Status.Completed, FinalGrade = 100  },
                    new Enrollment { CourseId = 2, StudentId = 3, EnrollmentDate = new DateTime(2010, 12, 12) , EnrollmentStatus = Status.Completed, FinalGrade = 100 },
                    new Enrollment { CourseId = 4, StudentId = 2, EnrollmentDate = new DateTime(2010, 12, 12) , EnrollmentStatus = Status.Completed, FinalGrade = 100  },
                    new Enrollment { CourseId = 5, StudentId = 5, EnrollmentDate = new DateTime(2010, 12, 12) , EnrollmentStatus = Status.Completed, FinalGrade = 100 }
                });

                context.SaveChanges();

            }
        }
    }
}
