using AICodeAnalyzer.DTOs.Dashboard;

namespace AICodeAnalyzer.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetDashboardSummaryAsync();
    }
}