using System.ComponentModel.DataAnnotations;

namespace Evebt_Registration_System.Models
{
    public class UserEvents
    {

        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        [Required]
        public DateTime EventDate { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }

        [Range(1, 10000)]
        public int TotalSeats { get; set; }

        [Range(0, 10000)]
        public int AvailableSeats { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        public string eventImage { get; set; } = "";
        public ICollection<EventRegistration> Registrations { get; set; }

    }
}
