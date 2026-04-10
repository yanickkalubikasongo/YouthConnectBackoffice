using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CityFromDto
    {
        [Required(ErrorMessage = "City name is required")]
        [StringLength(50, ErrorMessage = "City name cannot exceed 50 characters")]
        public string cityName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Province ID is required")]
        public Guid provinceId { get; set; } // référence à la province
    }
}