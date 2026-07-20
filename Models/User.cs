using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibrarySystem.API.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? PhoneNumber { get; set; }

        [MaxLength(250)]
        public string? Address { get; set; }

        [Required, MaxLength(20)]
        public string Role { get; set; } = "Member";

        public bool IsActive { get; set; } = true;

        public bool IsEmailVerified { get; set; } = false;

        // Refresh token fields
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        // Password reset / verification code fields
        public string? VerificationCode { get; set; }
        public DateTime? VerificationCodeExpiry { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        [InverseProperty("User")]
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();

        [InverseProperty("User")]
        public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
