using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineLearningPlatform_Efc03A.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[] { 1, " Masters Of Clarifies Propgramming Concepts and Improving Your Abelity To Reach out your First Jop ", "Programming/Development", null });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Biography", "EmailAddress", "FullName", "JoinningDate" },
                values: new object[,]
                {
                    { 1, "React Developer", "Omer@gmail.com", "Omer Said", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(20) },
                    { 2, "Angular Developer", "Ahmed@gmail.com", "Ahmed Amr", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(20) },
                    { 3, "React Developer", "Mostafa@gmail.com", "Mostafa Ahmed", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified).AddTicks(20) }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 2, "ProgramInfrastructure & More", "BackEnd", 1 },
                    { 3, "Designes & More", "FrontEnd", 1 },
                    { 4, "Front-end Development Using ReactFramework", "React", 3 },
                    { 5, "Front-end Development Using AngularFramework", "Angular", 3 }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "CategoryId", "CourseLevel", "Description", "IsPublished", "Price", "PublishedDate", "PublisherId", "Titel" },
                values: new object[,]
                {
                    { 1, 3, 1, null, false, 5000m, null, 1, "React Development" },
                    { 2, 3, 2, null, true, 7000m, new DateTime(2011, 10, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "React Development" },
                    { 3, 3, 3, null, false, 9000m, null, 3, "React Development" },
                    { 4, 3, 3, null, false, 11000m, null, 2, "Angular Development" },
                    { 5, 3, 1, null, true, 10000m, new DateTime(2015, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "React Develpment" },
                    { 6, 3, 2, null, true, 12000m, new DateTime(2016, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Angular Development" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);
        }
    }
}
