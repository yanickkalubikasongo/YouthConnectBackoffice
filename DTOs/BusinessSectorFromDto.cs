using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class BusinessSectorFromDto
    {
        [Required(ErrorMessage = "Sector name is required")]
        [StringLength(15, ErrorMessage = "Sector name cannot exceed 15 characters")]
        public string sectorName { get; set; } = string.Empty;
    }
}