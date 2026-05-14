using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CreateWorkshopModeDto
    {
        [Required(ErrorMessage = "Workshop mode name is required")] // obligatoire
        [Sanitize] // nettoyage automatique des espaces et validation
        [MaxLength(10, ErrorMessage = "Workshop mode name cannot exceed 10 characters")] // longueur max
        [Display(Name = "Workshop Mode Name")] // nom lisible dans les messages
        public string WorkshopModeName { get; set; } = null!;
    }

    public class WorkshopModeDto
    {
        public Guid WorkshopModeId { get; set; }

        [Sanitize] // nettoyage automatique des espaces
        [Display(Name = "Workshop Mode Name")] // nom lisible
        public string WorkshopModeName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}