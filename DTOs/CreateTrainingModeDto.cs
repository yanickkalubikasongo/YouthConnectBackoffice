using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CreateTrainingModeDto
    {
        [Required]
        [MaxLength(10)]
        public string TrainingModeName { get; set; } = string.Empty;
    }

    public class TrainingModeDto
    {
        public Guid TrainingModeId { get; set; }
        public string TrainingModeName { get; set; } = string.Empty;

        public DateOnly? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}