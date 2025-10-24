using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ContractMonthlyClaimSystem.Models
{
    public class SupportingDocument
    {
        [Key]
        public int DocumentID { get; set; }

        [Required]
        public int ClaimID { get; set; }

        [ForeignKey("ClaimID")]
        public Claim Claim { get; set; }

        [Required]
        public string FilePath { get; set; }

        [Required]
        public string FileName { get; set; }  // Add this to display original file name

        public DateTime UploadDate { get; set; } = DateTime.Now;

        public string? Notes { get; set; }
    }
}


