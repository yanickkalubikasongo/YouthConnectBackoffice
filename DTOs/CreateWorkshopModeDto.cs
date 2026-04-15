using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CreateWorkshopModeDto
    {
        [Required]
        [MaxLength(10)]
        public string WorkshopModeName { get; set; } = string.Empty;
    }

    public class WorkshopModeDto
    {
        public Guid WorkshopModeId { get; set; }
        public string WorkshopModeName { get; set; } = string.Empty;

        public DateOnly? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}