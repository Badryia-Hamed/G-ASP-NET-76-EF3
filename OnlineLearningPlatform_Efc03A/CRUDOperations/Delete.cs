using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform_Efc03A.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.CRUDOperations
{
    public class Delete
    {
        public static void Unenroll(int courseId, int studentId, OnlineLearningDbContext context)
        {
            var checkEnrollment = context.Enrollments.FirstOrDefault(E => E.CourseId == courseId && E.StudentId == studentId);
            if (checkEnrollment != null)
            {
                context.Remove(checkEnrollment);
                Console.WriteLine("Enrollment Deleted!");
                context.SaveChanges();
            }
            else
            {
                Console.WriteLine("This Compo of Ids are not exist!");
            }
        }

        public static void DeleteCategoryWithExeption(int categoryId, OnlineLearningDbContext context)
        {
            var deleted_Category = context.Categories.FirstOrDefault(C => C.Id == categoryId);
            try
            {
                context.Remove(deleted_Category);
                context.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
            }


        }
        public static void DeleteCategoryWithHandeldExeption(int categoryId, OnlineLearningDbContext context)
        {
            if (context.Categories.Any(C => C.Id == categoryId))
            {
                var hasSubcategories = context.Categories.Where(C => C.ParentCategoryId == categoryId).Any();
                if (hasSubcategories)
                {
                    Console.WriteLine("This Category has Subcategories, You can't delete it!");
                }
                else
                {
                    var deleted_Category = context.Categories.FirstOrDefault(C => C.Id == categoryId);
                    context.Remove(deleted_Category);
                    context.SaveChanges();
                }
            }


        }

        public static void DeleteCourseHasEnrollments(int courseId, OnlineLearningDbContext context)
        {
            var course = context.Courses.FirstOrDefault(C=>C.Id == courseId);
            if(course == null)
            {
                Console.WriteLine("This Course has no enrollments");
                return;

            }
            var enrollmentsBefore = context.Enrollments.Where(E => E.CourseId == courseId).ToList();
            if(!enrollmentsBefore.Any())
            {
                Console.WriteLine("This Course has no enrollments");
                return;
            }
            Console.WriteLine($"Enroolment before Delete : {enrollmentsBefore.Count}");
            context.Courses.Remove(course);
            context.SaveChanges();
            var enrollmentsAfter = context.Enrollments.Where(E => E.CourseId == courseId).ToList();
            Console.WriteLine($"Enroolment after Delete : {enrollmentsAfter.Count}");




        }
    }
}
