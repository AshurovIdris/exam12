using LibrarySystem.API.DTOs.Auth;
using LibrarySystem.API.Helpers;

namespace LibrarySystem.API.Interfaces
{
    public interface IAuthService
    {
        Task<Response<AuthResponseDto>> RegisterAsync(RegisterDto dto);
        Task<Response<AuthResponseDto>> LoginAsync(LoginDto dto);
        Task<Response<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);
        Task<Response<bool>> RevokeTokenAsync(int userId);
        Task<Response<bool>> ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<Response<bool>> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<Response<bool>> VerifyCodeAsync(VerifyCodeDto dto);
        Task<Response<bool>> ResetPasswordAsync(ResetPasswordDto dto);
    }
}
