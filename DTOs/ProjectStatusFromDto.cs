using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class ProjectStatusDto
    {
        [Required(ErrorMessage = "Project status name is required")]
        [StringLength(30, ErrorMessage = "Project status name cannot exceed 30 characters")]
        public string projectStatusName { get; set; } = string.Empty;
    }
}