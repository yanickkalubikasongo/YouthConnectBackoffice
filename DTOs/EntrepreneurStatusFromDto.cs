using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EntrepreneurStatusDto
    {
        [Required(ErrorMessage = "Entrepreneur status name is required")]
        [Sanitize]
        [StringLength(30, ErrorMessage = "Entrepreneur status name cannot exceed 30 characters")]
        [Display(Name = "Entrepreneur Status Name")]
        public string entrepreneurStatusName { get; set; } = null!;
    }
}