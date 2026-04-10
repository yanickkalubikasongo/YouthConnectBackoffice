using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EmploymentStatusDto
    {
        [Required(ErrorMessage = "Employment status name is required")]
        [StringLength(18, ErrorMessage = "Employment status name cannot exceed 18 characters")]
        public string employmentStatusName { get; set; } = string.Empty;
    }
}