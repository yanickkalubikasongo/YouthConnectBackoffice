using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class UpdateWorkshop
    {
        [Required]
        public Guid workshopStatusId { get; set; }
        public int duration { get; set; }
        public byte maximumParticipantWorkshop { get; set; }
    }
}