using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CreateTrainingModeDto
    {
        [Required]
        [MaxLength(10)]
        public string TrainingModeName { get; set; } = null!;
    }

    public class TrainingModeDto
    {
        public Guid TrainingModeId { get; set; }
        public string TrainingModeName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}