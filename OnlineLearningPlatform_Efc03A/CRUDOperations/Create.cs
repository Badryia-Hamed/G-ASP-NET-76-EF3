using OnlineLearningPlatform_Efc03A.Contexts;
using OnlineLearningPlatform_Efc03A.Enums;
using OnlineLearningPlatform_Efc03A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.CRUDOperations
{
    public class Create
    {
        // Create
        // Add-Instractor Method 
        public static void AddInstractor(Instructor instructor, OnlineLearningDbContext context)
        {
            context.Instructors.Add(instructor);
            context.SaveChanges();
            Console.WriteLine(instructor.Id);

        }

        //Add-Course Method
        public static void AddCourseToExistingInstructor(Course course, OnlineLearningDbContext context)
        {
            if (context.Categories.Any(C => C.Name.Contains("Backend")) && context.Instructors.Any(I => I.FullName.Contains("Mostafa Ahmed")))
            {
                context.Courses.Add(course);
            }
            else
            {
                Console.WriteLine("This Course Can't be Assigined To the Given Instructor or category!!");
            }
           
            context.SaveChanges();

        }

        //Add-Students Method
        public static void AddStudents(Student[] students, OnlineLearningDbContext context)
        {
            context.Students.AddRange(students);
            context.SaveChanges();
            foreach (var student in students)
            {
                Console.WriteLine(student.Id);
            }
        }


        //Add-Enrollment
        public static void AddEnrollment(int studentId, int courseId, OnlineLearningDbContext context)
        {
            var IsStudentExisst = context.Students.Any(s => s.Id == studentId);
            if (!IsStudentExisst)
            {
                Console.WriteLine("Student dose not Exist !");
                return;
            }
            var IsCourseExisst = context.Courses.Any(c => c.Id == courseId);
            if (!IsCourseExisst)
            {
                Console.WriteLine("Course dose not Exist !");
                return;
            }
            if (context.Enrollments.Any(E => E.CourseId == courseId && E.StudentId == studentId))
            {
                Console.WriteLine("This Enollment Added Before");
                return;
            }
            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.Now,
                EnrollmentStatus = Status.Completed
            };
            context.Enrollments.Add(enrollment);
            context.SaveChanges();


        }

    }
}
