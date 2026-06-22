using System.Security.Claims;
using AICodeAnalyzer.Data;
using AICodeAnalyzer.DTOs.Repository;
using AICodeAnalyzer.Interfaces;
using AICodeAnalyzer.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace AIReviewSystem.Services.Repository
{
    public class RepositoryService : IRepositoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RepositoryService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        // =========================
        // GET USER ID (SESSION SAFE)
        // =========================
        private int GetUserId()
        {
            var httpContext = _httpContextAccessor?.HttpContext;

            if (httpContext == null)
                return 0;

            var userIdString = httpContext.Session.GetString("UserId");

            if (int.TryParse(userIdString, out int userId))
                return userId;

            return 0;
        }

        // =========================
        // GET ALL REPOSITORIES
        // =========================
        public async Task<List<RepositoryDto>> GetAllRepositoriesAsync()
        {
            var userId = GetUserId();

            if (userId == 0)
                return new List<RepositoryDto>();

            return await _context.Repositories
                .Where(x => x.UserId == userId)
                .Select(x => new RepositoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    GitUrl = x.GitUrl,
                    Description = x.Description,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();
        }

        // =========================
        // ADD REPOSITORY
        // =========================
        public async Task<int> AddRepositoryAsync(CreateRepositoryDto dto)
        {
            var userId = GetUserId();

            if (userId == 0)
                throw new Exception("User not logged in");

            var entity = new AICodeAnalyzer.Models.Repository
            {
                Name = dto.Name,
                GitUrl = dto.GitUrl,
                Description = dto.Description,
                UserId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Repositories.Add(entity);
            await _context.SaveChangesAsync();

            return entity.Id;
        }

        // =========================
        // DELETE
        // =========================
        public async Task DeleteAsync(int id)
        {
            var repo = await _context.Repositories
                .FirstOrDefaultAsync(x => x.Id == id);

            if (repo != null)
            {
                _context.Repositories.Remove(repo);
                await _context.SaveChangesAsync();
            }
        }
    }
}