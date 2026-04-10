using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(ProvinceName), IsUnique = true)]
    public class Province
    {
        [Key]
        public Guid ProvinceId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(30)]
        public string ProvinceName { get; set; } = string.Empty;
        public ICollection<City> Cities { get; set; } = new List<City>();
        public ICollection<Entrepreneur> Entrepreneurs { get; set; } = new List<Entrepreneur>();

        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}