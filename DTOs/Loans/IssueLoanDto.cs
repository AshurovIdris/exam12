using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Loans
{
    public class IssueLoanDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        public int BookCopyId { get; set; }

        /// <summary>
        /// Number of days from now until the due date. Defaults to 14 if not provided.
        /// </summary>
        [Range(1, 90)]
        public int LoanPeriodDays { get; set; } = 14;

        [MaxLength(300)]
        public string? Notes { get; set; }
    }
}
