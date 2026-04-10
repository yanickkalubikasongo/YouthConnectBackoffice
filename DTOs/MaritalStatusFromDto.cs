using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class MaritalStatusFromDto
    {
        [Required(ErrorMessage = "Marital status name is required")]
        [StringLength(15, ErrorMessage = "Marital status name cannot exceed 15 characters")]
        public string maritalStatusName { get; set; } = string.Empty;
    }
}