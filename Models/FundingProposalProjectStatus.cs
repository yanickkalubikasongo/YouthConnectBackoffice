using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EquityYouthApp.Models
{
    public class FundingProposalProjectStatus
    {
        public Guid ProjectStatusId { get; set; }
        
        [ForeignKey(nameof(ProjectStatusId))]
        [JsonIgnore]
        public ProjectStatus ProjectStatus { get; set; } = null!;

        public Guid FundingProposalId { get; set; }
        [ForeignKey(nameof(FundingProposalId))]
        [JsonIgnore]
        public FundingProposal FundingProposal { get; set; } = null!;

        public bool IsActive { get; set; } = false;

        [Required]
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    }
}