using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EntrepreneurUpdateFromDto
    {
        [Required]
        public List<Guid> EntrepreneurIds { get; set; } = new();

        [Required]
        public Guid NewStatusId { get; set; }
    }
}