using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(BankName), IsUnique = true)]
    public class Bank
    {
        [Key]
        public Guid BankId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string BankName { get; set; } = string.Empty;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;

        public ICollection<Company> Companies { get; set; } = new List<Company>();
    }
}