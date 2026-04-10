using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
   public class BusinessSector
    {
        [Key]
        public Guid SectorId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(15)]
        public string SectorName { get; set; } = string.Empty;
       
        public DateOnly ?CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
        public ICollection<Company> Companies { get; set; } = new List<Company>();
    }
}