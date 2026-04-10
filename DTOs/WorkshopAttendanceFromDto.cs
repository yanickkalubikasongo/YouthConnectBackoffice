using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class WorkshopAttendanceFromDto
    {
        [Required(ErrorMessage = "Entrepreneur Id is required")]
        public Guid entrepreneurId { get; set; }

        [Required(ErrorMessage = "Workshop Id is required")]
        public Guid workshopId { get; set; }

        [Required]
        public bool isPresent { get; set; } = false;

        [Required(ErrorMessage = "Date is required")]
        public DateTime date { get; set; }

        [Required(ErrorMessage = "Minutes is required")]
        public short minutes { get; set; }
    }
}