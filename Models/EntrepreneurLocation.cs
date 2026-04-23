using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityYouthApp.Models
{
    public class EntrepreneurLocation
    {
        [Key]
        public Guid EntrepreneurLocationId { get; set; } = Guid.NewGuid();

        [Required]
        public decimal EntrepreneurLocationLatitude { get; set; }

        [Required]
        public decimal EntrepreneurLocationLongitude { get; set; }

        [MaxLength(250)]
        public string EntrepreneurLocationAddress { get; set; } = null!;

        // FK UNIQUE pour 1–1
        [Required]
        public Guid EntrepreneurId { get; set; }

        [ForeignKey(nameof(EntrepreneurId))]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }
}