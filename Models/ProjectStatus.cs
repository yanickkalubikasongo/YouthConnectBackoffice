using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(ProjectStatusName), IsUnique = true)]
    public class ProjectStatus
    {
        [Key]
        public Guid ProjectStatusId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(30)]
        public string ProjectStatusName { get; set; } = string.Empty;
        public ICollection<FundingProposal> FundingProposals { get; set; } = new List<FundingProposal>();

        public DateOnly ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}