using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Loans
{
    public class ReturnLoanDto
    {
        [Required]
        public int LoanId { get; set; }

        [MaxLength(300)]
        public string? Notes { get; set; }

        /// <summary>
        /// If true, marks any outstanding fine as paid at return time.
        /// </summary>
        public bool MarkFineAsPaid { get; set; } = false;
    }
}
