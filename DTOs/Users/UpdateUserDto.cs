using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Users
{
    public class UpdateUserDto
    {
        [MaxLength(100)]
        public string? FullName { get; set; }

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [MaxLength(20)]
        public string? Role { get; set; }

        public bool? IsActive { get; set; }
    }
}
