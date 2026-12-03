using System.ComponentModel.DataAnnotations;

namespace StudentHobbiesAPI.Models
{
    public class Hobby
    {
        [Key]
        public int HobbyId { get; set; }

        [Required]
        public string HobbyName { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string SkillLevel { get; set; } = string.Empty;

        public int HoursPerWeek { get; set; }

        public string Description { get; set; } = string.Empty;
    }
}