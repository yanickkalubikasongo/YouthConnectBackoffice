using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class WorkshopSessionAttendance
    {
        [Key]
        public Guid AttendanceId { get; set; } = Guid.NewGuid();
        public Guid EntrepreneurId { get; set; }
        public Guid WorkshopSessionId { get; set; }

        [Required]
        public bool IsPresent { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        public int Minutes { get; set; } = 0;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;

        [Required]
        public EntrepreneurWorkshopSession EntrepreneurWorkshopSession { get; set; } = null!;
    }
}