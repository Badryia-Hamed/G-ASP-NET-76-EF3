using OnlineLearningPlatform_Efc03A.Contexts;
using OnlineLearningPlatform_Efc03A.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.CRUDOperations
{
    public class Update
    {
        public static void ChangeCoursePrice(int courseId, decimal price, OnlineLearningDbContext context )
        {
            var modifiedCourse = context.Courses.FirstOrDefault(C => C.Id == courseId);
            if (price >=5000 && modifiedCourse != null)
            {
                modifiedCourse.Price = price;
                Console.WriteLine("Updating Complete :)");
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("There's No Course with the Id inserted!!");
            }

        }

        public static void UpdateProgress(int courseId, int studentId, decimal progress, OnlineLearningDbContext context)
        {
            var studentProgress = context.Enrollments.FirstOrDefault(E => E.CourseId == courseId && E.StudentId == studentId);
            if((progress> 0 && progress <= 100) && studentProgress != null)
            {
                if(progress == 100)
                {
                    studentProgress.EnrollmentStatus = Status.Completed;
                    studentProgress.ProgressPercentage = 100;
                    Console.WriteLine("Updated Complete :)");
                    context.SaveChanges();
                }
                else
                {
                    studentProgress.ProgressPercentage = progress;
                    context.SaveChanges();
                }

            }
            else if (studentProgress == null)
            {
                Console.WriteLine("There's No Student with the Id inserted!!");
            }
            else
            {
                Console.WriteLine("Wrong Progress Value!!");
            }
            
        }

        public static void PublishCourse(int courseId, OnlineLearningDbContext context)
        {
            var canPublished =  context.Courses.FirstOrDefault(C => C.Id == courseId && C.IsPublished == false);
            if(canPublished != null)
            {
                canPublished.IsPublished = true;
                canPublished.PublishedDate =  DateTime.Now;
                context.SaveChanges();
                Console.WriteLine("Published Successfully");
            }
            else
            {
                Console.WriteLine("Can't Find This Course!!");
            }
        }
    }
}
