using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(WorkshopModeName), IsUnique = true)]
    public class WorkshopMode
    {
        [Key]
        public Guid WorkshopModeId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(10)]
        public string WorkshopModeName { get; set; } = string.Empty;

        public ICollection<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = new List<EntrepreneurWorkshopSession>();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}