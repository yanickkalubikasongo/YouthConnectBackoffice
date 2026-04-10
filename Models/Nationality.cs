using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(NationalityName), IsUnique = true)]
    public class Nationality
    {
        [Key]
        public Guid NationalityId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(60)]
        public string NationalityName { get; set; } = string.Empty;
        public ICollection<Entrepreneur> Entrepreneurs { get; set; } = new List<Entrepreneur>();
        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}