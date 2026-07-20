using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.API.DTOs.Auth
{
    public class VerifyCodeDto
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Code { get; set; } = string.Empty;
    }
}
