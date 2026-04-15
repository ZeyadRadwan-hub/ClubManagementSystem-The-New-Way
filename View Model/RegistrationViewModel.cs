using ClubManagementSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace ClubManagementSystem.View_Model
{
    public class RegistrationViewModel
    {
        [Key]
        public int RegistrationId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string? SearchName { get; set; }
        public int MemberId { get; set; }
        public int ActivityId { get; set; }
        public List<Activityy>? Activities { get; set; } = new List<Activityy>();
        public List<Member>? Members { get; set; } = new List<Member>();
    }
}
