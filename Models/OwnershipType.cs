using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(OwnershipTypeName), IsUnique = true)]
    public class OwnershipType
    {
        [Key]
        public Guid OwnershipTypeId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(25)]
        public string OwnershipTypeName { get; set; } = string.Empty;
        public ICollection<Company> Companies { get; set; } = new List<Company>();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }

}