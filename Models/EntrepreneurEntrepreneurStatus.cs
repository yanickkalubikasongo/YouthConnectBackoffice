using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class EntrepreneurEntrepreneurStatus
    {
        public Guid EntrepreneurId { get; set; }
        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        public Guid EntrepreneurStatusId { get; set; }
        [ForeignKey(nameof(EntrepreneurStatusId))]
        [JsonIgnore]
        public EntrepreneurStatus EntrepreneurStatus { get; set; } = null!;

        public bool IsActive { get; set; } = false;

        [Required]
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}