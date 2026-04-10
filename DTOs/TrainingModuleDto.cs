using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class TrainingModuleDto
    {
        [Required(ErrorMessage = "The title is required")]
        [StringLength(100, ErrorMessage = "The title cannot exceed 100 characters")]
        public string title { get; set; } = string.Empty;

        [Required(ErrorMessage = "The duration is required")]
        public int duration { get; set; }

        [Required(ErrorMessage = "The maximum number of participants is required.")]
        [Range(1, 255, ErrorMessage = "The maximum number of participants must be between 1 and 255.")]
        public int MaximumParticipantTrainingModule { get; set; }

        [Required(ErrorMessage = "Bank name is required")]
        [StringLength(250, ErrorMessage = "Bank name cannot exceed 250 characters")]
        public string description { get; set; } = string.Empty;

    }
}