using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class TrainingSessionAttendance
    {
        [Key]
        public Guid AttendanceId { get; set; } = Guid.NewGuid();
        public Guid EntrepreneurId { get; set; }
        public Guid TrainingSessionId { get; set; }

        [Required]
        public bool IsPresent { get; set; }
        
        [Required]
        public DateTime Date { get; set; }

        public int Minutes { get; set; } = 0;

        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;

        [Required]
        public EntrepreneurTrainingSession EntrepreneurTrainingSession { get; set; } = null!;
    }
}