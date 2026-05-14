using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace EquityYouthApp.Models
{
    public class EntrepreneurLocation
    {
        [Key]
        public Guid EntrepreneurLocationId { get; set; } = Guid.NewGuid();

        public decimal EntrepreneurLocationLatitude { get; set; }

        public decimal EntrepreneurLocationLongitude { get; set; }

        [MaxLength(250)]
        public string EntrepreneurLocationAddress { get; set; } = null!;

        // FK UNIQUE pour 1–1
        [Required]
        public Guid EntrepreneurId { get; set; }

        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}