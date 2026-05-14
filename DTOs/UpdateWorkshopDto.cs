using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class UpdateWorkshop
    {
        [Required(ErrorMessage = "The Workshop Status Id is required")]
        public Guid workshopStatusId { get; set; }
        public int duration { get; set; }
        public byte maximumParticipantWorkshop { get; set; }
    }
}