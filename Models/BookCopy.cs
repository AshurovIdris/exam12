using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibrarySystem.API.Enums;

namespace LibrarySystem.API.Models
{
    public class BookCopy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(Book))]
        public int BookId { get; set; }
        public Book? Book { get; set; }

        [Required, MaxLength(50)]
        public string CopyCode { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? ShelfLocation { get; set; }

        [Required]
        public CopyStatus Status { get; set; } = CopyStatus.Available;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
    }
}
