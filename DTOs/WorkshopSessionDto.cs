using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
   public class WorkshopSessionDto : IValidatableObject
    {
        [Required(ErrorMessage = "Workshop is required.")]
        public Guid WorkshopId { get; set; }
        
        [Required(ErrorMessage = "Number Of Days is required.")]
        public int NumberOfDays { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "End date is required.")]
        public DateOnly EndDate { get; set; }

        [Required(ErrorMessage = "Start time is required.")]
        public TimeSpan StartTime { get; set; }

        [Required(ErrorMessage = "End time is required.")]
        public TimeSpan EndTime { get; set; }

        [MaxLength(150, ErrorMessage = "Location cannot exceed 150 characters.")]
        [Sanitize]
        [Display(Name = "Location")]
        public string? Location { get; set; }

        // Réintroduction de la propriété TrainerId
        [Required(ErrorMessage = "Trainer is required.")]
        public Guid TrainerId { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (EndDate < StartDate)
            {
                yield return new ValidationResult(
                    "End date must be after start date.",
                    new[] { nameof(EndDate), nameof(StartDate) });
            }

            if (EndDate == StartDate && EndTime <= StartTime)
            {
                yield return new ValidationResult(
                    "End time must be after start time when start and end dates are the same.",
                    new[] { nameof(EndTime), nameof(StartTime) });
            }
        }
    }
}