using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class UpdateTrainingDto
    {
        [Required]
        public Guid TrainingStatusId { get; set; }
        public int Duration { get; set; }
        public int MaximumParticipantTrainingModule { get; set; }
    }
}