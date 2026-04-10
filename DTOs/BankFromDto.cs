using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class BankFromDto
    {
        [Required(ErrorMessage = "Bank name is required")]
        [StringLength(100, ErrorMessage = "Bank name cannot exceed 100 characters")]
        public string bankName { get; set; } = string.Empty;
    }
}