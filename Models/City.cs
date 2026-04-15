using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(CityName), nameof(ProvinceId), IsUnique = true)]
    public class City
    {
        [Key]
        public Guid CityId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(50)]
        public string CityName { get; set; } = string.Empty;

        [Required]
        public Guid ProvinceId { get; set; }

        [ForeignKey(nameof(ProvinceId))]
        [JsonIgnore]
        public Province Province { get; set; } = null!;    
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}