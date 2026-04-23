using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EquityYouthApp.Models
{
    public class WorkshopSession
    {
        [Key]
        public Guid WorkshopSessionId { get; set; } = Guid.NewGuid();

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SessionOrder { get; set; }

        [Required]
        public Guid WorkshopId { get; set; }

        [ForeignKey(nameof(WorkshopId))]
        [JsonIgnore]
        public Workshop Workshop { get; set; } = null!;

        [Required]
        public DateOnly StartDate { get; set; }

        [Required]
        public int NumberOfDays { get; set; }

        [Required]
        public DateOnly EndDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [MaxLength(150)]
        public string? Location { get; set; }

        // Relation avec les participants (entrepreneurs ou autre)
        public ICollection<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = new List<EntrepreneurWorkshopSession>();
        public ICollection<TrainerWorkshopSession> TrainerWorkshopSessions { get; set; } = new List<TrainerWorkshopSession>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;
    }
}