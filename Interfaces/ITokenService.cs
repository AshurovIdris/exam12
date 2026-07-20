using System.Security.Claims;
using LibrarySystem.API.Models;

namespace LibrarySystem.API.Interfaces
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
    }
}
