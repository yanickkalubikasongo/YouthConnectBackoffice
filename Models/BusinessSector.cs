using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
   public class BusinessSector
    {
        [Key]
        public Guid SectorId { get; set; } = Guid.NewGuid();

        [Required]
        public string SectorName { get; set; } = null!;
       
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
        public ICollection<Company> Companies { get; set; } = new List<Company>();
    }
}