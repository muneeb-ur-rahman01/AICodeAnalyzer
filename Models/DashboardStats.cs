namespace AICodeAnalyzer.Models
{
    public class DashboardStats
    {
        public int TotalRepositories { get; set; }
        public int TotalScans { get; set; }
        public int TotalIssues { get; set; }
        public int CriticalIssues { get; set; }
    }
}