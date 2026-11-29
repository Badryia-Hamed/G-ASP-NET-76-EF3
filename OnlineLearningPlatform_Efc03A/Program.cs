using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform_Efc03A.Configurations;
using OnlineLearningPlatform_Efc03A.Contexts;
using OnlineLearningPlatform_Efc03A.CRUDOperations;
using OnlineLearningPlatform_Efc03A.Enums;
using OnlineLearningPlatform_Efc03A.Models;

namespace OnlineLearningPlatform_Efc03A
{
    internal class Program
    {   
        
        static void Main(string[] args)
        {
            using OnlineLearningDbContext context = new OnlineLearningDbContext();
            //Data Seeding 
            DbInitializer.SeedStudentData(context);
            DbInitializer.SeedEnrollmentData(context);

            #region Create

            #region Add-Instractor
            //var instructor = new Instructor
            //{
            //    FullName = "Ahmed Kamel",
            //    EmailAddress = "Ahmed651@gmail.com",
            //    JoinningDate = new DateTime(2029 / 11 / 18)
            //};

            //Create.AddInstractor(instructor, context); 
            #endregion

            #region Add Course To Existing Instructor
            //var course = new Course
            //{
            //    Titel = "PHPlarvel",
            //    Price = 12000,
            //    CategoryId = 2,
            //    IsPublished = true,
            //    PublishedDate = new DateTime(2026, 11, 18),
            //    PublisherId = 3
            //};

            //Create.AddCourseToExistingInstructor(course, context); 
            #endregion

            #region AddStudents
            //var students = new Student[]
            //{
            //    new Student{ FullName = "Amira Ahmed",EmailAddress = "Amira123@gmail.come",DateOfBirth = new DateOnly (1998, 1,1) } ,
            //    new Student{ FullName = "Jana Mohammed",EmailAddress = "Jana123@gmail.come",DateOfBirth = new DateOnly (1998, 1,1) } ,
            //    new Student{ FullName = "Kareem Ahmed",EmailAddress = "Kareem@gmail.come",DateOfBirth = new DateOnly (1999, 1,1) }
            //};
            //Create.AddStudents(students, context); 
            #endregion

            #region AddEnrollment
            //Create.AddEnrollment(10, 4, context);
            //Create.AddEnrollment(8, 4, context);
            #endregion

            #endregion

            #region Read

            #region Find Course By Id(Find) & By Name(FirstOrDefault)
            //Console.WriteLine(Read.FindCourseById(5, context));
            //Console.WriteLine(Read.FindCourseByName("React Develpment", context));
            #endregion

            #region Filter Courses

            //Read.FilterCourse(10000, 17000, context);
            #endregion

            #region Get Sub_Category Of Category
            //Read.GetCategoryHierarchy("Programming/Development", context); 
            #endregion


            #region Course roster
            //Read.GetStudentWithCourse(6, context);
            #endregion

            #endregion

            #region Update
            #region Change course price

            //Update.ChangeCoursePrice(1, 8000, context);
            //Update.ChangeCoursePrice(10, 8000, context); // This Id Not Exist 
            #endregion

            #region Update Prograss

            //Update.UpdateProgress(2, 1,100, context);  // This is Correct
            //Update.UpdateProgress(2, 1,1000, context); // Out Of Range 
            //Update.UpdateProgress(2, 10,1000, context);// Not Exist
            #endregion

            #region Publish Course
            //Update.PublishCourse(1, context); // Published Successfully
            //Update.PublishCourse(11, context); // Can't Find This Course!!
            #endregion
            #endregion

            #region Delete

            #region Unenroll
            //Delete.Unenroll(6, 5, context);
            //Delete.Unenroll(6, 15, context);
            #endregion

            #region Deleting Category
            //Delete.DeleteCategoryWithExeption(2, context); // Part 1
            //Delete.DeleteCategoryWithHandeldExeption(1, context); // Part 2 
            #endregion

            #region Deleting Course With Enrollments
            //Delete.DeleteCourseHasEnrollments(2,context);

            ////Explaination: The course and student has a Many to Many relationship which Represented In the Enrollment Entity.
            ////          And The Relationship Deleting Behavior For this relationship is setted to Cascade as default behavior,
            ////          so when you delete a Course the Enrollment related data to it will be deleted automatically.

            #endregion

            #endregion

            #region Bulk Operations
            #region Bulk price raise
            //var numberOfAffectedRows = context.Courses.ExecuteUpdate(C => C.SetProperty(C => C.Price, C => C.Price * 1.1m));
            //Console.WriteLine($"Number Of Affected Rows is : {numberOfAffectedRows}");
            #endregion

            #region Bulk delete
            //var numberOfDropedEnrollment = context.Enrollments.Where(E => E.EnrollmentStatus == Status.Dropped)
            //                                                  .ExecuteDelete();
            //Console.WriteLine($"Number of Deleted Rows : {numberOfDropedEnrollment}");
            #endregion
            #region MyRegion

            #endregion
            #endregion

        }
    }
}
