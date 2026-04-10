using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace EquityYouthApp.Models
{
    [Index(nameof(WorkshopTitle), IsUnique = true)]
    public class Workshop
    {
        [Key]
        public Guid WorkshopId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string WorkshopTitle { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        public string UnitOfTime { get; set; } = "Minutes";

        public Guid WorkshopStatusId { get; set; }
        [ForeignKey(nameof(WorkshopStatusId))]
        [JsonIgnore]
        public WorkshopStatus WorkshopStatus { get; set; } = null!;
        public short Duration { get; set; }

        [Range(1, 255)]
        public byte MaximumParticipantWorkshop { get; set; }
        public ICollection<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = new List<EntrepreneurWorkshopSession>();
        public DateTime ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}