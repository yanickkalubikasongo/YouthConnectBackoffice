using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EducationName), IsUnique = true)]
    public class Education
    {
        [Key]
        public Guid EducationId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(45)]
        public string EducationName { get; set; } = null!;
        public ICollection<Entrepreneur> Entrepreneurs { get; set; } = new List<Entrepreneur>();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}