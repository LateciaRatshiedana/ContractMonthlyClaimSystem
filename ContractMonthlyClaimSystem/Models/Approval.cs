using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractMonthlyClaimSystem.Models
{
    public class Approval
    {
        [Key]
        public int ApprovalID { get; set; }

        [Required]
        public int ClaimID { get; set; }

        [ForeignKey("ClaimID")]
        public Claim Claim { get; set; }

        [Required]
        public string ApprovedBy { get; set; }

        [Required]
        public string Role { get; set; } // e.g., "Coordinator" or "Manager"

        public DateTime DateApproved { get; set; } = DateTime.Now;
    }
}

