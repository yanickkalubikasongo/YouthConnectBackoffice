using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class RegistrationFormDto
    {
        // =====================
        // INFO ENTREPRENEUR
        // =====================
        [Required, StringLength(15)] public string firstName { get; set; } = null!;
        [Required, StringLength(15)] public string lastName { get; set; } = null!;
        [Required, StringLength(100)] public string addressEntrepreneur { get; set; } = null!;
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")] public decimal entrepreneurLocationLatitude { get; set; }
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")] public decimal entrepreneurLocationLongitude { get; set; }
        [Required] public char gender { get; set; }
        [Required] public Guid education { get; set; }
        [Required] public Guid maritalStatus { get; set; }
        [Required] public Guid provinceId { get; set; }
        [StringLength(30)] public string spouseFullName { get; set; } = null!;
        [Required] public Guid nationality { get; set; }
        [Required, StringLength(15), RegularExpression(@"^(?:\+243|0)([89]\d{8})$")] public string phoneNumber { get; set; } = null!;
        [Required, StringLength(250), EmailAddress] public string emailEntrepreneur { get; set; } = null!;

        // =====================
        // INFO COMPANY
        // =====================
        [Required, StringLength(100)] public string businessActivity { get; set; } = null!;
        [Required, StringLength(100)] public string companyName { get; set; } = null!;
        [Required] public Guid sector { get; set; }
        [Required] public Guid companyType { get; set; }
        [Required] public Guid employmentStatus { get; set; }
        [Required, StringLength(250)] public string companyAddress { get; set; } = null!;
        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")] public double companyLocationLatitude { get; set; }
        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")] public double companyLocationLongitude { get; set; }
        [Required, StringLength(30)] public string addressReference { get; set; } = null!;
        [Required, Range(1, short.MaxValue)] public short yearOfCreation { get; set; }
        [Required] public Guid cityOfEstablishment { get; set; }
        [Required, Range(1, short.MaxValue)] public short employeeCount { get; set; }
        
    }
}