using System.ComponentModel.DataAnnotations;
using EquityYouthApp.Services;

namespace EquityYouthApp.DTOs
{
    public class FundingProposal
    {
        // =====================
        // INFO PROJECT
        // =====================

        [Required, StringLength(100)] 
        public string fundingProposalName { get; set; } = null!;

        [Required, Range(1, short.MaxValue)]
        public short projectedJob { get; set; }

        [Required]
        [ValidationDecimal(18, 2)]
        public decimal requestedAmount { get; set; }

        [Required]
        [ValidationDecimal(18, 2)]
        public decimal estimatedRevenue { get; set; }
        
    }
}