using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CityFromDto
    {
        [Required(ErrorMessage = "City name is required")]
        [Sanitize]
        [StringLength(50, ErrorMessage = "City name cannot exceed 50 characters")]
        [Display(Name = "City Name")]
        public string cityName { get; set; } = null!;

        [Required(ErrorMessage = "Province ID is required")]
        public Guid provinceId { get; set; } // référence à la province
    }
}