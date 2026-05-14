using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EmploymentStatusDto
    {
        [Required(ErrorMessage = "Employment status name is required")]
        [Sanitize]
        [StringLength(18, ErrorMessage = "Employment status name cannot exceed 18 characters")]
        [Display(Name = "Employment Status Name")]
        public string employmentStatusName { get; set; } = null!;
    }
}