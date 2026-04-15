using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class TrainingSessionAttendanceBatchDto
    {
        [Required]
        public Guid TrainingSessionId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public List<EntrepreneurAttendanceItemDto> Attendances { get; set; } = new();
    }

    public class EntrepreneurAttendanceItemDto
    {
        [Required]
        public Guid EntrepreneurId { get; set; }

        [Required]
        public bool IsPresent { get; set; }

        public int Minutes { get; set; } = 0;
    }
}