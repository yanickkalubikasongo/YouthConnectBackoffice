using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EntrepreneurStatusDto
    {
        [Required(ErrorMessage = "Entrepreneur status name is required")]
        [StringLength(30, ErrorMessage = "Entrepreneur status name cannot exceed 30 characters")]

        public string entrepreneurStatusName { get; set; } = string.Empty;
    }
}