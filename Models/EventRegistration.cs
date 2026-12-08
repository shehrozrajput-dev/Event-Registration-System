using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Evebt_Registration_System.Models
{
    public class EventRegistration
    {
        [Key]
        public int RegistrationId { get; set; }


        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public ApplicationUser ApplicationUser { get; set; }


        [Required]
        public int EventId { get; set; }


        [ForeignKey(nameof(EventId))]
        public UserEvents Event { get; set; } = null!;

        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        public string Status { get; set; } = "Confirmed";






    }
}
