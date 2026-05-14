using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class RegistrationFormDto
    {
         // =====================
        // INFO RESPONSABLE PSI
        // =====================

        //[Required(ErrorMessage = "Responsible PSI is required")]
        //[Display(Name = "Responsible PSI")]
        public int ? responsible { get; set; }

        // =====================
        // INFO ENTREPRENEUR
        // =====================

        [Required(ErrorMessage = "First name is required")]
        [Sanitize]
        [StringLength(15, ErrorMessage = "First name cannot exceed 15 characters")]
        [Display(Name = "Prénom")]
        public string firstName { get; set; } = null!;

        [Required(ErrorMessage = "Last name is required")]
        [Sanitize]
        [StringLength(15, ErrorMessage = "Last name cannot exceed 15 characters")]
        [Display(Name = "Nom")]
        public string lastName { get; set; } = null!;

        [Required(ErrorMessage = "Address is required")]
        [Sanitize]
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        [Display(Name = "Adresse")]
        public string addressEntrepreneur { get; set; } = null!;

        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        [Display(Name = "Latitude Entrepreneur")]
        public decimal entrepreneurLocationLatitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        [Display(Name = "Longitude Entrepreneur")]
        public decimal entrepreneurLocationLongitude { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Genre")]
        public char gender { get; set; }

        [Required(ErrorMessage = "Education is required")]
        [Display(Name = "Éducation")]
        public Guid education { get; set; }

        [Required(ErrorMessage = "Marital status is required")]
        [Display(Name = "État civil")]
        public Guid maritalStatus { get; set; }

        [Required(ErrorMessage = "Province is required")]
        [Display(Name = "Province")]
        public Guid provinceId { get; set; }

        //[Sanitize]
        [StringLength(30, ErrorMessage = "Spouse full name cannot exceed 30 characters")]
        [Display(Name = "Nom complet du conjoint")]
        public string ? spouseFullName { get; set; }

        [Required(ErrorMessage = "Nationality is required")]
        [Display(Name = "Nationalité")]
        public Guid nationality { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(?:\+243|0)([89]\d{8})$", ErrorMessage = "Invalid phone number format")]
        public string phoneNumber { get; set; } = null!;

        [Required(ErrorMessage = "Email is required")]
        [Sanitize]
        [StringLength(250, ErrorMessage = "Email cannot exceed 250 characters")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email")]
        public string emailEntrepreneur { get; set; } = null!;

        // =====================
        // INFO COMPANY
        // =====================

        [Required(ErrorMessage = "Business activity is required")]
        [Sanitize]
        [StringLength(100, ErrorMessage = "Business activity cannot exceed 100 characters")]
        [Display(Name = "Activité de l'entreprise")]
        public string businessActivity { get; set; } = null!;

        [Required(ErrorMessage = "Company name is required")]
        [Sanitize]
        [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters")]
        [Display(Name = "Nom de l'entreprise")]
        public string companyName { get; set; } = null!;

        [Required(ErrorMessage = "Sector is required")]
        [Display(Name = "Secteur")]
        public Guid sector { get; set; }

        [Required(ErrorMessage = "Company type is required")]
        [Display(Name = "Type d'entreprise")]
        public Guid companyType { get; set; }

        [Required(ErrorMessage = "Employment status is required")]
        [Display(Name = "Statut d'emploi")]
        public Guid employmentStatus { get; set; }

        [Required(ErrorMessage = "Company address is required")]
        [Sanitize]
        [StringLength(250, ErrorMessage = "Company address cannot exceed 250 characters")]
        [Display(Name = "Adresse de l'entreprise")]
        public string companyAddress { get; set; } = null!;

        [Range(-90, 90, ErrorMessage = "Latitude must be between -90 and 90")]
        [Display(Name = "Latitude entreprise")]
        public decimal companyLocationLatitude { get; set; }

        [Range(-180, 180, ErrorMessage = "Longitude must be between -180 and 180")]
        [Display(Name = "Longitude entreprise")]
        public decimal companyLocationLongitude { get; set; }

        [Required(ErrorMessage = "Address reference is required")]
        [Sanitize]
        [StringLength(30, ErrorMessage = "Address reference cannot exceed 30 characters")]
        [Display(Name = "Référence d'adresse")]
        public string addressReference { get; set; } = null!;

        [Required(ErrorMessage = "Year of creation is required")]
        [Range(1, short.MaxValue, ErrorMessage = "Year of creation must be at least 1")]
        [Display(Name = "Année de création")]
        public short yearOfCreation { get; set; }

        [Required(ErrorMessage = "City of establishment is required")]
        [Display(Name = "Ville d'établissement")]
        public Guid cityOfEstablishment { get; set; }

        [Required(ErrorMessage = "Employee count is required")]
        [Range(1, short.MaxValue, ErrorMessage = "Employee count must be at least 1")]
        [Display(Name = "Nombre d'employés")]
        public short employeeCount { get; set; }
    }

    public class MultiRegistrationFormDto
    {
        [Required(ErrorMessage = "At least one entrepreneur is required")]
        [Display(Name = "Entrepreneurs")]
        public List<RegistrationFormDto> Entrepreneurs { get; set; } = new List<RegistrationFormDto>();
    }
}