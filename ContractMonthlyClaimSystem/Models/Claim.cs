using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.Models
{
    public class Claim
    {
        [Key]
        public int ClaimID { get; set; }

        [Required]
        public string LecturerID { get; set; }

        [Required]
        public string MonthYear { get; set; }

        [Required]
        public double TotalHours { get; set; }

        [Required]
        public double TotalAmount { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        // Navigation property
        public List<ClaimLine> ClaimLines { get; set; } = new List<ClaimLine>();
        public List<SupportingDocument> SupportingDocuments { get; set; } = new List<SupportingDocument>();


    }
}


