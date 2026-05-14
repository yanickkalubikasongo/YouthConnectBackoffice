using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class ProvinceFromDto
    {
        [Required(ErrorMessage = "Province name is required")]
        [Sanitize]
        [StringLength(30, ErrorMessage = "Province name cannot exceed 30 characters")]
        [Display(Name = "Province Name")]
        public string provinceName { get; set; } = null!;
    }
}