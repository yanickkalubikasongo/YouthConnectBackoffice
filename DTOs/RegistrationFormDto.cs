using System.ComponentModel.DataAnnotations;
using EquityYouthApp.Services;

namespace EquityYouthApp.DTOs
{
    public class RegistrationFormDto
    {
        // =====================
        // INFO ENTREPRENEUR
        // =====================
        [Required, StringLength(15)] public string firstName { get; set; } = string.Empty;
        [Required, StringLength(15)] public string lastName { get; set; } = string.Empty;
        [Required, StringLength(15)] public string middleName { get; set; } = string.Empty;
        [Required, StringLength(15)] public string nickname { get; set; } = string.Empty;
        [Required, StringLength(100)] public string addressEntrepreneur { get; set; } = string.Empty;
        [Required] public char gender { get; set; }
        [Required] public Guid education { get; set; }
        [Required] public Guid maritalStatus { get; set; }
        [Required] public Guid provinceId { get; set; }
        //[Required] public Guid entrepreneurStatus { get; set; }
        [Required, StringLength(15)] public string firstNameSpouse { get; set; } = string.Empty;
        [Required] public Guid nationality { get; set; }
        [Required, Range(0, 60)] public short DependentsCount { get; set; }
        [Required, StringLength(15), RegularExpression(@"^(?:\+243|0)([89]\d{8})$")] public string phoneNumber { get; set; } = string.Empty;
        [MaxLength(15), RegularExpression(@"^(?:\+243|0)([89]\d{8})$")] public string? faxNumber { get; set; }
        [Required, StringLength(500)] public string itineraryEntrepreneur { get; set; } = string.Empty;
        [Required, StringLength(250), EmailAddress] public string emailEntrepreneur { get; set; } = string.Empty;

        // =====================
        // INFO COMPANY
        // =====================
        [Required, StringLength(100)] public string businessActivity { get; set; } = string.Empty;
        [Required, StringLength(100)] public string companyName { get; set; } = string.Empty;
        [StringLength(10)] public string acronym { get; set; } = string.Empty;
        [Required] public Guid sector { get; set; }
        [Required] public Guid companyType { get; set; }
        [Required] public Guid employmentStatus { get; set; }
        [StringLength(100)] public string otherName { get; set; } = string.Empty;
        [Required, StringLength(250)] public string companyAddress { get; set; } = string.Empty;
        [Required, StringLength(30)] public string addressReference { get; set; } = string.Empty;
        [Required, StringLength(500)] public string companyItinerary { get; set; } = string.Empty;
        [Required] public DateOnly addressUpdatedAt { get; set; }
        [Required, Range(1, short.MaxValue)] public short yearOfCreation { get; set; }
        [Required] public Guid cityOfEstablishment { get; set; }
        [Required, Range(1, short.MaxValue)] public short employeeCount { get; set; }
        [Required] public Guid ownershipType { get; set; }
        [Required] public Guid bank { get; set; }
        [StringLength(30)] public string taxNumber { get; set; } = string.Empty;
        [StringLength(30)] public string registrationNumber { get; set; } = string.Empty;
        [Required, StringLength(250)] public string fundingProposalDescription { get; set; } = string.Empty;

        // =====================
        // INFO PROJECT
        // =====================

        [Required, StringLength(100)] 
        public string fundingProposalName { get; set; } = string.Empty;

        [Required, Range(1, short.MaxValue)]
        public short projectedJob { get; set; }

        [Required]
        [ValidationDecimal(18, 2)]
        public decimal requestedAmount { get; set; }

        [Required]
        [ValidationDecimal(18, 2)]
        public decimal estimatedRevenue { get; set; }
        
    }
}