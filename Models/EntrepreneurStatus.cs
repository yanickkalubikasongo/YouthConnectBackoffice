using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EntrepreneurStatusName), IsUnique = true)]
    public class EntrepreneurStatus
    {
        [Key]
        public Guid EntrepreneurStatusId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(30)]
        public string EntrepreneurStatusName { get; set; } = string.Empty;
        public ICollection<EntrepreneurEntrepreneurStatus> Entrepreneurs { get; set; } = new List<EntrepreneurEntrepreneurStatus>();
        
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ? UpdatedAt { get; set; } = null;
    }

}