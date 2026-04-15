using System.ComponentModel.DataAnnotations;

namespace ClubManagementSystem.Models
{
    public class Activityy
    {
        [Key]
        public int ActivityId { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int Duration { get; set; }
        public List<Registration>? Activity_Registrations { get; set; } = new List<Registration>();
    }
}
