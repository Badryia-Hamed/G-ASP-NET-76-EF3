using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform_Efc03A.Contexts;
using OnlineLearningPlatform_Efc03A.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineLearningPlatform_Efc03A.CRUDOperations
{
    public class Read
    {
        //Reed
        //Find Course
        public static string? FindCourseById(int? courseId, OnlineLearningDbContext context)
        {
            var courseById = context.Courses.Find(courseId);
            if (courseById != null)
            {
                return $"{courseById.Id}, {courseById.Titel}, {courseById.Price}, {courseById.IsPublished}, {courseById.PublishedDate},{courseById.PublisherId}";
            }
            return null;
        }
        public static string? FindCourseByName(string courseName, OnlineLearningDbContext context)
        {

            var courseByName = context.Courses.FirstOrDefault(c => c.Titel == courseName);
            if (courseByName != null)
            {

                return $"{courseByName.Id}, {courseByName.Titel}, {courseByName.Price}, {courseByName.IsPublished}, {courseByName.PublishedDate},{courseByName.PublisherId}";
            }
            return null;
        }

        // Filter Courses
        public static void FilterCourse(decimal minPrice, decimal maxPrice, OnlineLearningDbContext context)
        {
            var filterdCourse = context.Courses.Where(C => C.Price >= minPrice && C.Price <= maxPrice)
                                               .OrderByDescending(C => C.Price)
                                               .Select(C => new
                                               {
                                                   C.Titel,
                                                   C.Price,
                                                   C.CourseLevel

                                               })
                                               .ToList();
            foreach (var item in filterdCourse)
            {
                Console.WriteLine($"Course Titel : {item.Titel}, Price : {item.Price}, Level :{item.CourseLevel}\n");
            }
        }

        //Get Category Hierarchy
        public static void GetCategoryHierarchy(string categoryName, OnlineLearningDbContext context)
        {
            var categories = context.Categories.Where(C => C.ParentCategory.Name == categoryName && C.ParentCategory != null)
                                               .ToList();
            Console.WriteLine($"{categoryName}");
            foreach (var category in categories)
            {
                Console.WriteLine("  " + category.Name);
            }
        }

        // Print Students are Enrolled in a Course,
        // Thier Names
        public static void GetStudentWithCourse(int courseId ,OnlineLearningDbContext context)
        {
            var studentIds = context.Enrollments.Where(C => C.CourseId == courseId)
                                                .Select(C => C.StudentId)
                                                .ToList();
            var students  = context.Students.Where(s => studentIds.Contains(s.Id)).ToList();
            Console.WriteLine($"Number of enrolled students: {students.Count}");
            foreach (var std in students)
            {
                Console.WriteLine($"{std.FullName}");
            }
        }



    }
}
