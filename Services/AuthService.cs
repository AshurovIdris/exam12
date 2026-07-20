using System.Security.Claims;
using LibrarySystem.API.Data;
using LibrarySystem.API.DTOs.Auth;
using LibrarySystem.API.Helpers;
using LibrarySystem.API.Interfaces;
using LibrarySystem.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LibrarySystem.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly JwtSettings _jwtSettings;

        public AuthService(
            AppDbContext context,
            ITokenService tokenService,
            IEmailService emailService,
            IOptions<JwtSettings> jwtSettings)
        {
            _context = context;
            _tokenService = tokenService;
            _emailService = emailService;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<Response<AuthResponseDto>> RegisterAsync(RegisterDto dto)
        {
            var emailExists = await _context.Users.AnyAsync(u => u.Email.ToLower() == dto.Email.ToLower());
            if (emailExists)
            {
                return Response<AuthResponseDto>.FailResponse("Email is already registered.");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                Role = UserRoles.Member,
                IsActive = true,
                IsEmailVerified = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var authResponse = await GenerateAuthResponseAsync(user);
            return Response<AuthResponseDto>.SuccessResponse(authResponse, "Registration successful.");
        }

        public async Task<Response<AuthResponseDto>> LoginAsync(LoginDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                return Response<AuthResponseDto>.FailResponse("Invalid email or password.");
            }

            if (!user.IsActive)
            {
                return Response<AuthResponseDto>.FailResponse("Your account has been deactivated. Please contact the administrator.");
            }

            var authResponse = await GenerateAuthResponseAsync(user);
            return Response<AuthResponseDto>.SuccessResponse(authResponse, "Login successful.");
        }

        public async Task<Response<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto)
        {
            var principal = _tokenService.GetPrincipalFromExpiredToken(dto.AccessToken);
            if (principal == null)
            {
                return Response<AuthResponseDto>.FailResponse("Invalid access token.");
            }

            var userIdClaim = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim, out var userId))
            {
                return Response<AuthResponseDto>.FailResponse("Invalid token payload.");
            }

            var user = await _context.Users.FindAsync(userId);
            if (user == null ||
                user.RefreshToken != dto.RefreshToken ||
                user.RefreshTokenExpiryTime == null ||
                user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return Response<AuthResponseDto>.FailResponse("Invalid or expired refresh token.");
            }

            var authResponse = await GenerateAuthResponseAsync(user);
            return Response<AuthResponseDto>.SuccessResponse(authResponse, "Token refreshed successfully.");
        }

        public async Task<Response<bool>> RevokeTokenAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return Response<bool>.FailResponse("User not found.");
            }

            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Token revoked successfully.");
        }

        public async Task<Response<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
            {
                return Response<bool>.FailResponse("User not found.");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            {
                return Response<bool>.FailResponse("Current password is incorrect.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Password changed successfully.");
        }

        public async Task<Response<bool>> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            // Do not reveal whether the email exists.
            if (user == null)
            {
                return Response<bool>.SuccessResponse(true, "If that email is registered, a verification code has been sent.");
            }

            var code = new Random().Next(100000, 999999).ToString();
            user.VerificationCode = code;
            user.VerificationCodeExpiry = DateTime.UtcNow.AddMinutes(15);
            await _context.SaveChangesAsync();

            await _emailService.SendVerificationCodeAsync(user.Email, user.FullName, code);

            return Response<bool>.SuccessResponse(true, "If that email is registered, a verification code has been sent.");
        }

        public async Task<Response<bool>> VerifyCodeAsync(VerifyCodeDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null || user.VerificationCode != dto.Code ||
                user.VerificationCodeExpiry == null || user.VerificationCodeExpiry <= DateTime.UtcNow)
            {
                return Response<bool>.FailResponse("Invalid or expired verification code.");
            }

            return Response<bool>.SuccessResponse(true, "Code verified successfully.");
        }

        public async Task<Response<bool>> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower());

            if (user == null || user.VerificationCode != dto.Code ||
                user.VerificationCodeExpiry == null || user.VerificationCodeExpiry <= DateTime.UtcNow)
            {
                return Response<bool>.FailResponse("Invalid or expired verification code.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.VerificationCode = null;
            user.VerificationCodeExpiry = null;
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Response<bool>.SuccessResponse(true, "Password reset successfully.");
        }

        private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
        {
            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays);
            await _context.SaveChangesAsync();

            return new AuthResponseDto
            {
                UserId = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiry = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpiryMinutes)
            };
        }
    }
}
