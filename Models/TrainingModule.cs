using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityYouthApp.Models
{
    [Index(nameof(TrainingTitle), IsUnique = true)]
    public class TrainingModule
    {
        [Key]
        public Guid TrainingModuleId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string TrainingTitle { get; set; } = string.Empty;

        [Required, MaxLength(250)]  
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        public string UnitOfTime { get; set; } = "Minutes";

        [Range(1, 255)]
        public int MaximumParticipantTrainingModule { get; set; }

        public Guid TrainingStatusId { get; set; }
        [ForeignKey(nameof(TrainingStatusId))]
        [JsonIgnore]
        public TrainingStatus TrainingStatus { get; set; } = null!;

        public int Duration { get; set; }

        public ICollection<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}