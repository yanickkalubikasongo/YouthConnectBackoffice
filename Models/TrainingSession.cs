using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EquityYouthApp.Models
{
    public class TrainingSession
    {
        [Key]
        public Guid TrainingSessionId { get; set; } = Guid.NewGuid();

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SessionOrder { get; set; }

        [Required]
        public Guid TrainingModuleId { get; set; }

        [ForeignKey(nameof(TrainingModuleId))]
        [JsonIgnore]
        public TrainingModule TrainingModule { get; set; } = null!;

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Required]
        public int NumberOfDays { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [MaxLength(150)]
        public string? Location { get; set; }

        public ICollection<EntrepreneurTrainingSession> EntrepreneurTrainingSessions { get; set; } = new List<EntrepreneurTrainingSession>();
        public ICollection<TrainerTrainingSession> TrainerTrainingSessions { get; set; } = new List<TrainerTrainingSession>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
    }
}