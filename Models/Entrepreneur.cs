using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityYouthApp.Models
{
    public class Entrepreneur
    {
        [Key]
        public Guid EntrepreneurId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(15)]
        public string FirstName { get; set; } = string.Empty;

        [Required, MaxLength(15)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(15)]
        public string MiddleName { get; set; } = string.Empty;

        [MaxLength(15)]
        public string Nickname { get; set; } = string.Empty;

        [Required]
        public string PhoneNumber { get; set; } = string.Empty;

        [MaxLength(15)]
        public string? FaxNumber { get; set; } = null;

        public int DependentsCount { get; set; }

        [EmailAddress, MaxLength(250)]
        public string EmailEntrepreneur { get; set; } = string.Empty;

        [MaxLength(100)]
        public string AddressEntrepreneur { get; set; } = string.Empty;

        [MaxLength(1)]
        [Required]
        public char GenderEntrepreneur { get; set; }

        [Required]
        public Guid ProvinceId { get; set; }

        [ForeignKey(nameof(ProvinceId))]
        [JsonIgnore]
        public Province Province { get; set; } = null!;

        [MaxLength(500)]
        [Required]
        public string EntrepreneurItinerary { get; set; } = string.Empty;

        [Required]
        public Guid NationalityId { get; set; }
        [ForeignKey(nameof(NationalityId))]
        [JsonIgnore]
        public Nationality Nationality { get; set; } = null!;

        [Required]
        public Guid EducationId { get; set; }

        [ForeignKey(nameof(EducationId))]
        [JsonIgnore]
        public Education Education { get; set; } = null!;

        // 1..1 inverse Company
        public Company? Company { get; set; }

        [Required]
        public Guid EntrepreneurStatusId { get; set; }

        [ForeignKey(nameof(EntrepreneurStatusId))]
        [JsonIgnore]
        public EntrepreneurStatus EntrepreneurStatus { get; set; } = null!;

        // Dans Entrepreneur
        [Required]
        public Guid MaritalStatusId { get; set; }

        [ForeignKey(nameof(MaritalStatusId))]
        [JsonIgnore]
        public MaritalStatus MaritalStatus { get; set; } = null!;

        [Required]
        public Guid EmploymentStatusId { get; set; }

        [ForeignKey(nameof(EmploymentStatusId))]
        [JsonIgnore]
        public EmploymentStatus EmploymentStatus { get; set; } = null!;

        public Guid? SpouseId { get; set; }

        [ForeignKey(nameof(SpouseId))]
        public Entrepreneur? Spouse { get; set; }
        public ICollection<EntrepreneurTrainingSession> EntrepreneurTrainingSessions { get; set; } = new List<EntrepreneurTrainingSession>();
        public ICollection<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = new List<EntrepreneurWorkshopSession>();
        public FundingProposal FundingProposal { get; set; } = null!;

        public DateTime ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}