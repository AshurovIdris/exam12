using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Books
{
    public class CreateBookCopyDto
    {
        [Required]
        public int BookId { get; set; }

        [MaxLength(50)]
        public string? CopyCode { get; set; }

        [MaxLength(100)]
        public string? ShelfLocation { get; set; }
    }
}
