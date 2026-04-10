using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class EntrepreneurUpdateFromDto
    {
        [Required(ErrorMessage = "Entrepreneur Id is required")]
        public Guid entrepreneurId { get; set; }

        [Required(ErrorMessage = "Certified is required")]
        public bool certified { get; set; }
    }
}