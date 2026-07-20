using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Books
{
    public class CreateBookDto
    {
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
        public int CategoryId { get; set; }

        /// <summary>
        /// Optional: number of copies to auto-create with this book (each gets an auto-generated CopyCode).
        /// </summary>
        [Range(0, 1000)]
        public int InitialCopies { get; set; } = 0;
    }
}
