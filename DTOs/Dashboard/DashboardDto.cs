namespace AICodeAnalyzer.DTOs.Dashboard
{
    public class DashboardDto
    {
        public int TotalRepositories { get; set; }
        public int TotalScans { get; set; }
        public int TotalIssues { get; set; }
        public int CriticalIssues { get; set; }

        public double HealthScore { get; set; }
    }
}
