namespace EquityYouthApp.Models
{
    public class TrainerTrainingSession
    {
        public Guid TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;

        public Guid TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
    }
}