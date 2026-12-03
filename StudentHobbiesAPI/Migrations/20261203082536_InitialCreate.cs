using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentHobbiesAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hobbies",
                columns: table => new
                {
                    HobbyId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HobbyName = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "TEXT", nullable: false),
                    SkillLevel = table.Column<string>(type: "TEXT", nullable: false),
                    HoursPerWeek = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hobbies", x => x.HobbyId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FullName = table.Column<string>(type: "TEXT", nullable: false),
                    College = table.Column<string>(type: "TEXT", nullable: false),
                    Program = table.Column<string>(type: "TEXT", nullable: false),
                    YearInProgram = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteMajorCourse = table.Column<string>(type: "TEXT", nullable: false),
                    FavoriteElectiveCourse = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "HobbyId", "Category", "Description", "HobbyName", "HoursPerWeek", "SkillLevel" },
                values: new object[,]
                {
                    { 1, "Creative", "Creating nail designs and practicing different styles.", "Nail Art", 5, "Intermediate" },
                    { 2, "Technology", "Learning to edit videos and work with editing software.", "Video Editing", 3, "Beginner" },
                    { 3, "Entertainment", "Reading books during free time.", "Reading", 2, "Intermediate" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "StudentId", "College", "FavoriteElectiveCourse", "FavoriteMajorCourse", "FullName", "Program", "YearInProgram" },
                values: new object[] { 1, "UC Clermont College", "STAT 1031", "IT2020", "Urooj Waseem", "Information Technology", "Sophomore" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hobbies");

            migrationBuilder.DropTable(
                name: "Students");
        }
    }
}
