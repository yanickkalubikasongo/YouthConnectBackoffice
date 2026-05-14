using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class WorkshopFromDto
    {
        [Required(ErrorMessage = "Workshop title is required")]
        [Sanitize]
        [StringLength(100, ErrorMessage = "Workshop title cannot exceed 100 characters")]
        [Display(Name = "workshop Title")]
        public string workshopTitle { get; set; } = null!;

        [Required(ErrorMessage = "Description is required")]
        [Sanitize]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [Display(Name = "Description")]
        public string description { get; set; } = null!;

        [Required(ErrorMessage = "The duration is required")]
        public short duration { get; set; }

        [Range(1, 255)]
        public byte MaximumParticipantWorkshop { get; set; }
    }
}