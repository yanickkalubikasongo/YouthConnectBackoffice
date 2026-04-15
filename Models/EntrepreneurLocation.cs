using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class EntrepreneurLocation
    {
        [Key]
        public Guid EntrepreneurLocationId { get; set; }
        public decimal EntrepreneurLocationLatitude { get; set; }
        public decimal EntrepreneurLocationLongitude { get; set; }

        [MaxLength(250)]
        public string EntrepreneurLocationAddress { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}   