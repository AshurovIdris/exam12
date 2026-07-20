using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Books
{
    public class UpdateBookDto
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        [MaxLength(150)]
        public string? Author { get; set; }

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [MaxLength(100)]
        public string? Publisher { get; set; }

        public int? PublicationYear { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [MaxLength(300)]
        public string? CoverImageUrl { get; set; }

        public int? CategoryId { get; set; }
    }
}
