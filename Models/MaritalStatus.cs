using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(MaritalStatusName), IsUnique = true)]
    public class MaritalStatus
    {
        [Key]
        public Guid MaritalStatusId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(15)]
        public string MaritalStatusName { get; set; } = string.Empty;
        public ICollection<Entrepreneur> Entrepreneurs { get; set; } = new List<Entrepreneur>();

        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}