using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class NationalityFromDto
    {
        [Required(ErrorMessage = "Nationality name is required")]
        [Sanitize]
        [StringLength(60, ErrorMessage = "Nationality name cannot exceed 60 characters")]
        [Display(Name = "Nationality Name")]
        public string nationalityName { get; set; } = null!;
    }
}