using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EntrepreneurId), nameof(TrainingSessionId), IsUnique = true)]
    public class EntrepreneurTrainingSession
    {
        public Guid EntrepreneurId { get; set; }
        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        public Guid TrainingSessionId { get; set; }
        [ForeignKey(nameof(TrainingSessionId))]
        [JsonIgnore]
        public TrainingSession TrainingSession { get; set; } = null!;
        
        public Guid TrainingModeId { get; set; }
        [ForeignKey(nameof(TrainingModeId))]
        [JsonIgnore]
        public TrainingMode TrainingMode { get; set; } = null!;
        public DateTime ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
        public ICollection<TrainingSessionAttendance> TrainingSessionAttendance { get; set; } = new List<TrainingSessionAttendance>();
    }
}