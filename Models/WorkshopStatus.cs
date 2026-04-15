using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(WorkshopStatusName), IsUnique = true)]
    public class WorkshopStatus
    {
        [Key]
        public Guid WorkshopStatusId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(30)]
        public string WorkshopStatusName { get; set; } = string.Empty;
        public ICollection<Workshop> Workshops { get; set; } = new List<Workshop>();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}