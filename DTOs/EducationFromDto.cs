using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EducationFormDto
    {
        [Required(ErrorMessage = "Education name is required")]
        [Sanitize]
        [StringLength(45, ErrorMessage = "Education name cannot exceed 45 characters")]
        [Display(Name = "Education Name")]
        public string educationName { get; set; } = null!;
    }
}