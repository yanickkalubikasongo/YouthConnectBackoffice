using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CompanyTypeFromDto
    {
        [Required(ErrorMessage = "Company type name is required")]
        [StringLength(25, ErrorMessage = "Company type name cannot exceed 25 characters")]
        public string companyTypeName { get; set; } = string.Empty;
    }
}