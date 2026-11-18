using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineLearningPlatform_Efc03A.Migrations
{
    /// <inheritdoc />
    public partial class SeedingAllData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StudentLevel",
                table: "courses",
                newName: "CourseLevel");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[] { 1, " Masters Of Clarifies Propgramming Concepts and Improving Your Abelity To Reach out your First Jop ", "Programming/Development", null });

            migrationBuilder.InsertData(
                table: "Instructors",
                columns: new[] { "Id", "Biography", "EmailAddress", "FullName", "JoinningDate" },
                values: new object[,]
                {
                    { 1, "Front-end Developer", "Omer@gmail.com", "Omer Said", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "Mobile Developer", "Ahmed@gmail.com", "Ahmed Amr", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Backend Developer", "Mostafa@gmail.com", "Mostafa Ahmed", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 2, "Every Wep Tecnology", "WebDevelopment", 1 },
                    { 3, "Designes & More", "Front-End", 2 },
                    { 6, "ProgramInfrastructure & More", "Back-End", 2 }
                });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "Id", "CategoryId", "CourseLevel", "Description", "IsPublished", "Price", "PublishedDate", "PublisherId", "Titel" },
                values: new object[,]
                {
                    { 1, 2, 1, null, false, 5000m, null, 1, "Front End Development" },
                    { 3, 2, 3, null, false, 9000m, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Front End Development" },
                    { 5, 2, 3, null, true, 11000m, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Front End Development" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name", "ParentCategoryId" },
                values: new object[,]
                {
                    { 4, "Front-end Development Using ReactFramework", "React", 3 },
                    { 5, "Front-end Development Using AngularFramework", "Angular", 3 },
                    { 7, "Backend Development Using Asp.Net", "Asp.Net", 6 },
                    { 8, "Backend Development Using Node.Js", "Node.Js", 6 }
                });

            migrationBuilder.InsertData(
                table: "courses",
                columns: new[] { "Id", "CategoryId", "CourseLevel", "Description", "IsPublished", "Price", "PublishedDate", "PublisherId", "Titel" },
                values: new object[,]
                {
                    { 2, 5, 2, null, true, 7000m, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Front End Angular" },
                    { 4, 4, 1, null, true, 10000m, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Front End React" },
                    { 6, 7, 2, null, true, 12000m, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Asp.net Development" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Instructors",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.RenameColumn(
                name: "CourseLevel",
                table: "courses",
                newName: "StudentLevel");
        }
    }
}
