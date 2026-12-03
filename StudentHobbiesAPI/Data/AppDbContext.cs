using Microsoft.EntityFrameworkCore;
using StudentHobbiesAPI.Models;

namespace StudentHobbiesAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        public DbSet<Hobby> Hobbies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    StudentId = 1,
                    FullName = "Urooj Waseem",
                    College = "UC Clermont College",
                    Program = "Information Technology",
                    YearInProgram = "Sophomore",
                    FavoriteMajorCourse = "IT2020",
                    FavoriteElectiveCourse = "STAT 1031"
                }
            );

            modelBuilder.Entity<Hobby>().HasData(
                new Hobby
                {
                    HobbyId = 1,
                    HobbyName = "Nail Art",
                    Category = "Creative",
                    SkillLevel = "Intermediate",
                    HoursPerWeek = 5,
                    Description = "Creating nail designs and practicing different styles."
                },
                new Hobby
                {
                    HobbyId = 2,
                    HobbyName = "Video Editing",
                    Category = "Technology",
                    SkillLevel = "Beginner",
                    HoursPerWeek = 3,
                    Description = "Learning to edit videos and work with editing software."
                },
                new Hobby
                {
                    HobbyId = 3,
                    HobbyName = "Reading",
                    Category = "Entertainment",
                    SkillLevel = "Intermediate",
                    HoursPerWeek = 2,
                    Description = "Reading books during free time."
                }
            );
        }
    }
}