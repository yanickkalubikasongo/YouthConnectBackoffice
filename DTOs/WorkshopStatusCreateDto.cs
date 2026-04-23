using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class WorkshopStatusCreateDto
    {
        [Required, MaxLength(30)]
        public string WorkshopStatusName { get; set; } = null!;
    }

    public class WorkshopStatusUpdateDto
    {
        [Required, MaxLength(30)]
        public string WorkshopStatusName { get; set; } = null!;
    }

    public class WorkshopStatusReadDto
    {
        public Guid WorkshopStatusId { get; set; }
        public string WorkshopStatusName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}