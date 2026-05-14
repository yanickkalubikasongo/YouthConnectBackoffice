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
        public string FirstName { get; set; } = null!;

        [Required, MaxLength(15)]
        public string LastName { get; set; } = null!;

        [Required]
        public string PhoneNumber { get; set; } = null!;

        [EmailAddress, MaxLength(250)]
        public string EmailEntrepreneur { get; set; } = null!;

        [MaxLength(100)]
        public string AddressEntrepreneur { get; set; } = null!;

        [Required, MaxLength(1)]
        public char GenderEntrepreneur { get; set; }

        [Required]
        public Guid ProvinceId { get; set; }

        [ForeignKey(nameof(ProvinceId))]
        [JsonIgnore]
        public Province ? Province { get; set; }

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

        public Company? Company { get; set; }

        // 1–1 navigation ONLY
        public EntrepreneurLocation? EntrepreneurLocation { get; set; }

        [Required]
        public Guid MaritalStatusId { get; set; }

        [ForeignKey(nameof(MaritalStatusId))]
        [JsonIgnore]
        public MaritalStatus MaritalStatus { get; set; } = null!;

        //[Required]
        public int ? PsiId { get; set; }

        [ForeignKey(nameof(PsiId))]
        [JsonIgnore]
        public Psi ? Psi { get; set; }

        [Required]
        public Guid EmploymentStatusId { get; set; }

        [ForeignKey(nameof(EmploymentStatusId))]
        [JsonIgnore]
        public EmploymentStatus EmploymentStatus { get; set; } = null!;

        public Guid? SpouseId { get; set; }
        public Spouse? Spouse { get; set; }

        public ICollection<EntrepreneurTrainingSession> EntrepreneurTrainingSessions { get; set; } = new List<EntrepreneurTrainingSession>();
        public ICollection<EntrepreneurWorkshopSession> EntrepreneurWorkshopSessions { get; set; } = new List<EntrepreneurWorkshopSession>();
        public ICollection<EntrepreneurEntrepreneurStatus> EntrepreneurEntrepreneurStatuses { get; set; } = new List<EntrepreneurEntrepreneurStatus>();
        public FundingProposal? FundingProposal { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}