using Employee_Management_System.Models;

namespace Employee_Management_System.Services
{
    public interface ITokenService
    {
        Task<string> GenerateAccessTokenAsync(AppUser user, IList<string> roles);
        (string Token, DateTime ExpiresAt) GenerateRefreshToken();
    }
}
