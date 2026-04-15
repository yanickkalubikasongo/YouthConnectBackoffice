using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(TrainingStatusName), IsUnique = true)]
    public class TrainingStatus
    {
        [Key]
        public Guid TrainingStatusId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(30)]
        public string TrainingStatusName { get; set; } = string.Empty;
        public ICollection<TrainingModule> TrainingModules { get; set; } = new List<TrainingModule>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}