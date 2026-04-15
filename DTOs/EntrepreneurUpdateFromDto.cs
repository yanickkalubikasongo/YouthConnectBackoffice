using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
   public class EntrepreneurUpdateFromDto
{
    [Required(ErrorMessage = "Entrepreneur Id is required")]
    public Guid entrepreneurId { get; set; }

    [Required(ErrorMessage = "Status Id is required")]
    public Guid entrepreneurStatusId { get; set; }
}
}