using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.API.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Author { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [MaxLength(100)]
        public string? Publisher { get; set; }

        public int? PublicationYear { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(300)]
        public string? CoverImageUrl { get; set; }

        [Required]
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<BookCopy> Copies { get; set; } = new List<BookCopy>();
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

        [NotMapped]
        public int AvailableCopiesCount => Copies?.Count(c => c.Status == Enums.CopyStatus.Available) ?? 0;
    }
}
