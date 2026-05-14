using System.ComponentModel.DataAnnotations;
using EquityYouthApp.Services;

namespace EquityYouthApp.DTOs
{
    public class FundingProposal
    {
        // =====================
        // INFO PROJECT
        // =====================

        [Required(ErrorMessage = "Funding proposal name is required")] // obligatoire
        [Sanitize] // nettoyage automatique des espaces et validation
        [StringLength(100, ErrorMessage = "Funding proposal name cannot exceed 100 characters")] // longueur max
        [Display(Name = "Funding Proposal Name")] // nom lisible dans les messages
        public string fundingProposalName { get; set; } = null!;

        [Required(ErrorMessage = "Projected job count is required")]
        [Range(1, short.MaxValue, ErrorMessage = "Projected job must be at least 1")]
        [Display(Name = "Projected Job")]
        public short projectedJob { get; set; }

        [Required(ErrorMessage = "Requested amount is required")]
        [ValidationDecimal(18, 2)]
        [Display(Name = "Requested Amount")]
        public decimal requestedAmount { get; set; }

        [Required(ErrorMessage = "Estimated revenue is required")]
        [ValidationDecimal(18, 2)]
        [Display(Name = "Estimated Revenue")]
        public decimal estimatedRevenue { get; set; }
    }
}