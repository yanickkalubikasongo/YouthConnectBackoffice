using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EducationFormDto
    {
        [Required(ErrorMessage = "Education name is required")]
        [StringLength(45, ErrorMessage = "Education name cannot exceed 45 characters")]
        public string educationName { get; set; } = string.Empty;
    }
}