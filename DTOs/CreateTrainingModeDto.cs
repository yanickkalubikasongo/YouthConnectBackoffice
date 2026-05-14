using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class CreateTrainingModeDto
    {
        [Required(ErrorMessage = "Training mode name is required")] // champ obligatoire
        [Sanitize] // nettoyage automatique des espaces et validation
        [MaxLength(10, ErrorMessage = "Training mode name cannot exceed 10 characters")] // longueur max
        [Display(Name = "Training Mode Name")] // nom lisible dans les messages d'erreur
        public string TrainingModeName { get; set; } = null!;
    }

    public class TrainingModeDto
    {
        public Guid TrainingModeId { get; set; }

        [Sanitize] // nettoyage automatique des espaces
        [Display(Name = "Training Mode Name")] // nom lisible
        public string TrainingModeName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}