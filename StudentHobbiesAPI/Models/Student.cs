using System.ComponentModel.DataAnnotations;

namespace StudentHobbiesAPI.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string College { get; set; } = string.Empty;

        [Required]
        public string Program { get; set; } = string.Empty;

        [Required]
        public string YearInProgram { get; set; } = string.Empty;

        [Required]
        public string FavoriteMajorCourse { get; set; } = string.Empty;

        [Required]
        public string FavoriteElectiveCourse { get; set; } = string.Empty;
    }
}