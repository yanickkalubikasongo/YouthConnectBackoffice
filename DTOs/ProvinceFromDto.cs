using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class ProvinceFromDto
    {
        [Required(ErrorMessage = "Province name is required")]
        [StringLength(30, ErrorMessage = "Province name cannot exceed 30 characters")]
        public string provinceName { get; set; } = string.Empty;
    }
}