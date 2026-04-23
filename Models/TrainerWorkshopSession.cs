namespace EquityYouthApp.Models
{
    public class TrainerWorkshopSession
    {
        public Guid TrainerId { get; set; }
        public Trainer Trainer { get; set; } = null!;

        public Guid WorkshopSessionId { get; set; }
        public WorkshopSession WorkshopSession { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
    }
}