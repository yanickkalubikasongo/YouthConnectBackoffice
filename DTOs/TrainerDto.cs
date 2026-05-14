using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class TrainerDto
    {   
        [Required(ErrorMessage = "Full name is required")]
        [Sanitize]
        [MaxLength(100)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = null!; // Nom complet de l'entraîneur
    }

    // Exemple de DTO pour TrainerTrainingSession
    public class TrainerTrainingSessionDto
    {
        public Guid TrainerTrainingSessionId { get; set; }

        public string SessionName { get; set; } = null!;
    }

    // Exemple de DTO pour TrainerWorkshopSession
    public class TrainerWorkshopSessionDto
    {
        public Guid TrainerWorkshopSessionId { get; set; }
        public string WorkshopTitle { get; set; } = null!;
    }
}