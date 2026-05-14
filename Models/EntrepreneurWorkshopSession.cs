using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EntrepreneurId), nameof(WorkshopSessionId), IsUnique = true)]
    public class EntrepreneurWorkshopSession
    {
        public Guid EntrepreneurId { get; set; }
        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        public Guid WorkshopSessionId { get; set; }
        [ForeignKey(nameof(WorkshopSessionId))]
        [JsonIgnore]
        public WorkshopSession WorkshopSession { get; set; } = null!;

        public Guid WorkshopModeId { get; set; }
        [ForeignKey(nameof(WorkshopModeId))]
        [JsonIgnore]
        public WorkshopMode WorkshopMode { get; set; } = null!;
        public DateTime ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;

        public ICollection<WorkshopSessionAttendance> WorkshopSessionAttendance { get; set; } = new List<WorkshopSessionAttendance>();
    }
}