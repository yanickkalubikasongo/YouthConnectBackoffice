using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class ProjectStatusDto
    {
        [Required(ErrorMessage = "Project status name is required")]
        [Sanitize]
        [StringLength(30, ErrorMessage = "Project status name cannot exceed 30 characters")]
        [Display(Name = "Project Status Name")]
        public string projectStatusName { get; set; } = null!;
    }
}