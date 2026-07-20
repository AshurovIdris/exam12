using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Users
{
    public class CreateUserDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6), MaxLength(100)]
        public string Password { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [Required, MaxLength(20)]
        public string Role { get; set; } = "Member";
    }
}
