using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(TrainingModeName), IsUnique = true)]
    public class TrainingMode
    {
        [Key]
        public Guid TrainingModeId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(10)]
        public string TrainingModeName { get; set; } = string.Empty;
        public ICollection<EntrepreneurTrainingSession> EntrepreneurTrainingSessions { get; set; } = new List<EntrepreneurTrainingSession>();

        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}