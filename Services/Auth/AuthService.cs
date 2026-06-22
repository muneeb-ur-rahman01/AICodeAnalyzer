using AIReviewSystem.Interfaces;
using AICodeAnalyzer.DTOs.Auth;
using AICodeAnalyzer.Data;
using AICodeAnalyzer.Models;
using Microsoft.EntityFrameworkCore;

namespace AIReviewSystem.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<string> RegisterAsync(RegisterDto dto)
        {
            var user = new User
            {
                UserName = dto.UserName,
                Email = dto.Email,
                PasswordHash = dto.Password
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return "OK";
        }

        public async Task<User?> LoginAsync(LoginDto dto)
        {
            return await _context.Users.FirstOrDefaultAsync(x =>
                x.Email == dto.Email &&
                x.PasswordHash == dto.Password);
        }
    }
}