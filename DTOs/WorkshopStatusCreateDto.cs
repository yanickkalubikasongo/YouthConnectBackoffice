using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.DTOs
{
    public class WorkshopStatusCreateDto
    {
        [Required, MaxLength(30)]
        [Sanitize]
        [Display(Name = "Workshop Status Name")]
        public string WorkshopStatusName { get; set; } = null!;
    }

    public class WorkshopStatusUpdateDto
    {
        [Required(ErrorMessage = "The Workshop Status Name is required"), MaxLength(30)]
        [Sanitize]
        [Display(Name = "Workshop Status Name")]
        public string WorkshopStatusName { get; set; } = null!;
    }

    public class WorkshopStatusReadDto
    {
        public Guid WorkshopStatusId { get; set; }
        public string WorkshopStatusName { get; set; } = null!;

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}