using AICodeAnalyzer.DTOs.Auth;
using AICodeAnalyzer.Models;

namespace AIReviewSystem.Interfaces
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(RegisterDto dto);

        Task<User?> LoginAsync(LoginDto dto); // 👈 FIXED
    }
}