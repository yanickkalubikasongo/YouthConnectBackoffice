using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EquityYouthApp.Models
{
    [Index(nameof(EntrepreneurId), IsUnique = true)]
    public class FundingProposal
    {
        [Key]
        public Guid FundingProposalId { get; set; } = Guid.NewGuid();

        [Required, MaxLength(100)]
        public string FundingProposalName { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string FundingProposalDescription { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RequestedAmount { get; set; }

        [Required]
        public short ProjectedJobs { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal EstimatedRevenue { get; set; }

        [Required]
        public Guid EntrepreneurId { get; set; }
        [ForeignKey(nameof(EntrepreneurId))]
        [JsonIgnore]
        public Entrepreneur Entrepreneur { get; set; } = null!;

        [Required]
        public Guid ProjectStatusId { get; set; }
        [ForeignKey(nameof(ProjectStatusId))]
        [JsonIgnore]
        public ProjectStatus ProjectStatus { get; set; } = null!;

        public DateTime ? CreatedAt { get; set; } = null;
        public DateTime ? UpdatedAt { get; set; } = null;
    }
}