using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubManagementSystem.Models
{
    public class Registration
    {
        [Key]
        public int RegistrationId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public int MemberId { get; set; }
        [ForeignKey(nameof(MemberId))]
        public Member? Member { get; set; }
        public int ActivityId { get; set; }
        [ForeignKey(nameof(ActivityId))]
        public Activityy? Activity { get; set; }
    }
}
