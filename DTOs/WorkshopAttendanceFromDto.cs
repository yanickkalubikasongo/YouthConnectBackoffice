using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class WorkshopAttendanceBatchDto
    {
        [Required]
        public Guid WorkshopSessionId { get; set; }

        [Required]
        public DateTime Date { get; set; }

        public List<WorkshopAttendanceItemDto> Attendances { get; set; } = new();
    }

    public class WorkshopAttendanceItemDto
    {
        [Required]
        public Guid EntrepreneurId { get; set; }

        [Required]
        public bool IsPresent { get; set; }

        public int Minutes { get; set; } = 0;
    }
}