using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class WorkshopFromDto
    {
        [Required(ErrorMessage = "Workshop title is required")]
        [StringLength(100, ErrorMessage = "Workshop title cannot exceed 100 characters")]
        public string workshopTitle { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string description { get; set; } = string.Empty;

        [Required(ErrorMessage = "The duration is required")]
        public short duration { get; set; }

        [Range(1, 255)]
        public byte MaximumParticipantWorkshop { get; set; }
    }
}