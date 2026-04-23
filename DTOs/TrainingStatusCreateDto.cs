using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class TrainingStatusCreateDto
    {
        [Required, MaxLength(30)]
        public string TrainingStatusName { get; set; } = null!;
    }

    public class TrainingStatusUpdateDto
    {
        [Required, MaxLength(30)]
        public string TrainingStatusName { get; set; } = null!;
    }

    public class TrainingStatusReadDto
    {
        public Guid TrainingStatusId { get; set; }
        public string TrainingStatusName { get; set; } = null!;

        public DateOnly? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}