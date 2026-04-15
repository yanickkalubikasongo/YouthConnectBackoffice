using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class Spouse
    {
        [Key]
        public Guid SpouseId { get; set; } = Guid.NewGuid();

        [MaxLength(30)]
        [Required]
        public string SpouseFullName { get; set; } = string.Empty;
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}