using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EntrepreneurId), IsUnique = true)]
    public class Company
    {
        [Key]
        public Guid CompanyId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string CompanyName { get; set; } = null!;

        [MaxLength(50)]
        public string AddressReference { get; set; } = null!;

        // 1–1 relation (navigation only)
        public CompanyLocation CompanyLocation { get; set; } = null!;

        [Required]
        public DateOnly AddressUpdatedAt { get; set; }

        [Required]
        public short EmployeeCount { get; set; }

        [Required]
        public Guid CityOfEstablishmentId { get; set; }

        [ForeignKey(nameof(CityOfEstablishmentId))]
        [JsonIgnore]
        public City City { get; set; } = null!;

        [Required]
        public short YearOfCreation { get; set; }

        [Required, MaxLength(100)]
        public string BusinessActivity { get; set; } = null!;

        [Required]
        public Guid CompanyTypeId { get; set; }

        [ForeignKey(nameof(CompanyTypeId))]
        [JsonIgnore]
        public CompanyType CompanyType { get; set; } = null!;

        [Required]
        public Guid SectorId { get; set; }

        [ForeignKey(nameof(SectorId))]
        [JsonIgnore]
        public BusinessSector BusinessSector { get; set; } = null!;

        [Required]
        public Guid EntrepreneurId { get; set; }

        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}