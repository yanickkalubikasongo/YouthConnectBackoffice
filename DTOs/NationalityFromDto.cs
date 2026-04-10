using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class NationalityFromDto
    {
        [Required(ErrorMessage = "Nationality name is required")]
        [StringLength(60, ErrorMessage = "Nationality name cannot exceed 60 characters")]
        public string nationalityName { get; set; } = string.Empty;
    }
}