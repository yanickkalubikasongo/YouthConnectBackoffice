using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EmploymentStatusName), IsUnique = true)]
    public class EmploymentStatus
    {
        [Key]
        public Guid EmploymentStatusId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(18)]
        public string EmploymentStatusName { get; set; } = string.Empty;
        public ICollection<Entrepreneur> Entrepreneurs { get; set; } = new List<Entrepreneur>();

        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}