using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(CompanyTypeName), IsUnique = true)]
    public class CompanyType
    {
        [Key]
        public Guid CompanyTypeId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(25)]
        public string CompanyTypeName { get; set; } = string.Empty;
        public ICollection<Company> Companies { get; set; } = new List<Company>();

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }

}