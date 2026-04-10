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
        public string CompanyName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string OtherName { get; set; } = string.Empty;

        [MaxLength(10)]
        public string Acronym { get; set; } = string.Empty;

        [MaxLength(30)]
        public string TaxNumber { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string CompanyAddress { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string AddressReference { get; set; } = string.Empty;

        [Required]
        public DateOnly AddressUpdatedAt { get; set; } // date de la derniere adresse

        [Required]
        public short EmployeeCount { get; set; }

        [Required]
        public Guid CityOfEstablishmentId { get; set; }

        [ForeignKey(nameof(CityOfEstablishmentId))]
        [JsonIgnore]
        public City City { get; set; } = null!;

        [Required]
        public short YearOfCreation { get; set; }
        
        [MaxLength(500)]
        [Required]
        public string CompanyItinerary { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string BusinessActivity { get; set; } = string.Empty;

        [Required]
        public Guid CompanyTypeId { get; set; }

        [ForeignKey(nameof(CompanyTypeId))]
        [JsonIgnore]
        public CompanyType CompanyType { get; set; } = null!;

        [Required]
        public Guid BankId { get; set; }

        [ForeignKey(nameof(BankId))]
        [JsonIgnore]
        public Bank Bank { get; set; } = null!;

        [Required]
        public Guid SectorId { get; set; }

        [ForeignKey(nameof(SectorId))]
        [JsonIgnore]
        public BusinessSector BusinessSector { get; set; } = null!;

        [Required]
        public Guid OwnershipTypeId { get; set; }

        [ForeignKey(nameof(OwnershipTypeId))]
        [JsonIgnore]
        public OwnershipType OwnershipType { get; set; } = null!;

        // 1..1 Entrepreneur
        [Required]
        public Guid EntrepreneurId { get; set; }

        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        [MaxLength(30)]
        public string RegistrationNumber { get; set; } = string.Empty;

        public DateTime ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}