using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CompanyTypeFromDto
    {
        [Required(ErrorMessage = "Company type name is required")]
        [Sanitize]
        [StringLength(25, ErrorMessage = "Company type name cannot exceed 25 characters")]
        [Display(Name = "Company Type Name")]
        public string companyTypeName { get; set; } = null!;
    }
}