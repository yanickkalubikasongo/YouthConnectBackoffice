using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class TrainerDto
    {   
        [Required]
        [MaxLength(100)]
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