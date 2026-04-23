using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class Trainer
    {
        [Key]
        public Guid TrainerId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
        public ICollection<TrainerTrainingSession> TrainerTrainingSessions { get; set; } = new List<TrainerTrainingSession>();
        public ICollection<TrainerWorkshopSession> TrainerWorkshopSessions { get; set; } = new List<TrainerWorkshopSession>();
    }
}