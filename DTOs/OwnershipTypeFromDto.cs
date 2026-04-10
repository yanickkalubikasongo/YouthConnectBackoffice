using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class OwnershipTypeFromDto
    {
        [Required(ErrorMessage = "Ownership type name is required")]
        [StringLength(25, ErrorMessage = "Ownership type name cannot exceed 25 characters")]
        public string ownershipTypeName { get; set; } = string.Empty;
    }
}