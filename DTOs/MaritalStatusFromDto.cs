using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class MaritalStatusFromDto
    {
        [Required(ErrorMessage = "Marital status name is required")]
        [Sanitize]
        [StringLength(15, ErrorMessage = "Marital status name cannot exceed 15 characters")]
        [Display(Name = "Marital Status Name")]
        public string maritalStatusName { get; set; } = null!;
    }
}