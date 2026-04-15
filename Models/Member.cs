using System.ComponentModel.DataAnnotations;

namespace ClubManagementSystem.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        public string? Name { get; set; }
        [StringLength(maximumLength:11,MinimumLength =11)]
        public string? Phone { get; set; }
        public List<Registration>? Member_Registrations { get; set; } = new List<Registration>();
    }
}