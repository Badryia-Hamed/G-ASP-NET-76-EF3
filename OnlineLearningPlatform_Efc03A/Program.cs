using OnlineLearningPlatform_Efc03A.Configurations;
using OnlineLearningPlatform_Efc03A.Contexts;
using OnlineLearningPlatform_Efc03A.Enums;
using OnlineLearningPlatform_Efc03A.Models;

namespace OnlineLearningPlatform_Efc03A
{
    internal class Program
    {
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
            context.Courses.Add(course);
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
        public static void AddEnrollment(int studentId,int courseId, OnlineLearningDbContext context)
        {
            var IsStudentExisst = context.Students.Any(s => s.Id == studentId);
            if(!IsStudentExisst)
            {
                Console.WriteLine("Student dose not Exist !");
                return;
            }
            var IsCourseExisst = context.Courses.Any(c => c.Id == courseId);
            if(!IsCourseExisst)
            {
                Console.WriteLine("Course dose not Exist !");
                return;
            }
            if(context.Enrollments.Any(E=>E.CourseId ==courseId && E.StudentId == studentId))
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
        static void Main(string[] args)
        {
            using OnlineLearningDbContext context = new OnlineLearningDbContext();

            //Data Seeding 
            DbInitializer.SeedStudentData(context);
            DbInitializer.SeedEnrollmentData(context);

            #region Create
            // Create 
            // Instructor
            var instructor = new Instructor
            {
                FullName = "Ahmed Kamel",
                EmailAddress = "Ahmed651@gmail.com",
                JoinningDate = new DateTime(2029 / 11 / 18)
            };
            AddInstractor(instructor, context);

            // Course
            var course = new Course
            {
                Titel = "PHPlarvel",
                Price = 12000,
                CategoryId = 6,
                IsPublished = true,
                PublishedDate = new DateTime(2026, 11, 18),
                PublisherId = 3
            };
            if (context.Categories.Any(C => C.Name.Contains("Back-End")) && context.Instructors.Any(I => I.FullName.Contains("Mostafa Ahmed")))
            {
                AddCourseToExistingInstructor(course, context);
            }
            else
            {
                Console.WriteLine("This Course Can't be Assigined To the Given Instructor or category!!");
            }

            //Students
            var students = new Student[]
            {
                new Student{ FullName = "Amira Ahmed",EmailAddress = "Amira123@gmail.come",DateOfBirth = new DateOnly (1998, 1,1) } ,
                new Student{ FullName = "Jana Mohammed",EmailAddress = "Jana123@gmail.come",DateOfBirth = new DateOnly (1998, 1,1) } ,
                new Student{ FullName = "Kareem Ahmed",EmailAddress = "Kareem@gmail.come",DateOfBirth = new DateOnly (1999, 1,1) }
            };
            AddStudents(students, context);

            //Enroll A Student : When (Student | Course ) are Exist  &&  Course is (Published)  && Student Must not be Enrolled yet
            AddEnrollment(7, 4, context); 
            #endregion


        }
    }
}
