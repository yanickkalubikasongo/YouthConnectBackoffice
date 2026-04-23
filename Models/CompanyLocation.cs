using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class CompanyLocation
    {
        [Key]
        public Guid CompanyLocationId { get; set; }

        public decimal CompanyLocationLatitude { get; set; }
        public decimal CompanyLocationLongitude { get; set; }

        [MaxLength(250)]
        public string CompanyLocationAddress { get; set; } = null!;
        
        public Guid CompanyId { get; set; }
        public Company Company { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}