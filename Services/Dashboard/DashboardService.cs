using AICodeAnalyzer.Common.Enums;
using AICodeAnalyzer.Data;
using AICodeAnalyzer.DTOs.Dashboard;
using AICodeAnalyzer.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AIReviewSystem.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DashboardService(
            ApplicationDbContext context,
            IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<DashboardDto> GetDashboardSummaryAsync()
        {
            var userIdStr = _httpContextAccessor.HttpContext?.Session.GetString("UserId");

            if (!int.TryParse(userIdStr, out int userId))
                userId = 0;

            var totalRepositories = await _context.Repositories
                .Where(x => x.UserId == userId)
                .CountAsync();

            var totalScans = await _context.ScanHistories
                .Where(x => x.Repository.UserId == userId)
                .CountAsync();

            var totalIssues = await _context.CodeIssues.CountAsync()
                             + await _context.SecurityIssues.CountAsync();

            var criticalIssues = await _context.SecurityIssues
                .CountAsync(x => x.Severity == SeverityLevel.Critical);

            return new DashboardDto
            {
                TotalRepositories = totalRepositories,
                TotalScans = totalScans,
                TotalIssues = totalIssues,
                CriticalIssues = criticalIssues,
                HealthScore = totalIssues == 0 ? 100 : Math.Max(0, 100 - (totalIssues * 0.5))
            };
        }
    }
}