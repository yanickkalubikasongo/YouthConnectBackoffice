using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class TrainingStatusCreateDto
    {
        [Required(ErrorMessage = "Training status name is required")]
        [Sanitize]
        [MaxLength(30, ErrorMessage = "Training status name cannot exceed 30 characters")]
        [Display(Name = "Training Status Name")]
        public string TrainingStatusName { get; set; } = null!;
    }

    public class TrainingStatusUpdateDto
    {
        [Required(ErrorMessage = "Training status name is required")]
        [Sanitize]
        [MaxLength(30, ErrorMessage = "Training status name cannot exceed 30 characters")]
        [Display(Name = "Training Status Name")]
        public string TrainingStatusName { get; set; } = null!;
    }

    public class TrainingStatusReadDto
    {
        public Guid TrainingStatusId { get; set; }
        [Sanitize]
        [Display(Name = "Training Status Name")]
        public string TrainingStatusName { get; set; } = null!;

        public DateOnly? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}