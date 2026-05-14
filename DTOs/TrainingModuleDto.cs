using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class TrainingModuleDto
    {
        [Required(ErrorMessage = "Title is required")]
        [Sanitize] // nettoyage automatique des espaces et validation
        [StringLength(100, ErrorMessage = "The title cannot exceed 100 characters")]
        [Display(Name = "Title")]
        public string title { get; set; } = null!;

        [Required(ErrorMessage = "Duration is required")]
        [Display(Name = "Duration (hours)")]
        public int duration { get; set; }

        [Required(ErrorMessage = "Maximum number of participants is required")]
        [Range(1, 255, ErrorMessage = "The maximum number of participants must be between 1 and 255")]
        [Display(Name = "Maximum Participants")]
        public int MaximumParticipantTrainingModule { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [Sanitize] // nettoyage automatique des espaces
        [StringLength(250, ErrorMessage = "Description cannot exceed 250 characters")]
        [Display(Name = "Description")]
        public string description { get; set; } = null!;
    }
}