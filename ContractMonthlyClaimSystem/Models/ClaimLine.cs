using System;
using System.ComponentModel.DataAnnotations;

namespace ContractMonthlyClaimSystem.Models
{
    public class ClaimLine
    {
        [Key]
        public int ClaimLineID { get; set; }

        [Required]
        public int ClaimID { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateWorked { get; set; }

        [Required]
        public decimal HoursWorked { get; set; }

        [Required]
        public decimal RateUsed { get; set; }
    }
}

